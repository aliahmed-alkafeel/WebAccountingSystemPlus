
using AccountingSystem.DTOs;
using AccountingSystem.Entities;
using AccountingSystem.Exceptions.NotFound;
using AccountingSystem.Repositories.Interfaces;
using AccountingSystem.Services.Interfaces;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using WebAccountingSystem.Server.DTOs;
using WebAccountingSystem.Server.DTOs.ItemDTOs;
using WebAccountingSystem.Server.Exceptions;
using WebAccountingSystem.Server.Extensions;

namespace AccountingSystem.Services.Implementations
{
    public class ItemService : IItemService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly ICurrencyService _currencyService;
        private readonly ILoggerManager _logger;

        public ItemService(
            IUnitOfWork unitOfWork,
            ICurrencyService currencyService,
            ILoggerManager logger)
        {
            _unitOfWork = unitOfWork;
            _currencyService = currencyService;
            _logger = logger;
        }

        private IQueryable<ItemDto> ItemsWithStock(bool includeCategory = true) =>
            from item in _unitOfWork.Repository<Item>().NoTrackingSelect()
            select new ItemDto
            {
                Id = item.Id,
                CreatedUserId = item.CreatedById ?? Guid.Empty,
                Name = item.Name,
                Barcode = item.Barcode,
                Price = item.Price,
                StockQuantity = item.BillItems
                    .Where(line => !line.IsDeleted && !line.Bill.IsDeleted)
                    .Sum(line => line.Bill.BillType == BillType.In ? line.Qty :
                                 line.Bill.BillType == BillType.Out ? -line.Qty : 0),
                IsActive = item.IsActive,
                Notes = item.Notes,
                CategoryGuid = item.CategoryGuid,
                Category = includeCategory ? new CategoryDto
                {
                    Id = item.Category.Id,
                    CreatedUserId = item.Category.CreatedById ?? Guid.Empty,
                    Name = item.Category.Name,
                    IsActive = item.Category.IsActive
                } : null!
            };

        public async Task<List<ItemDto>> GetAllItemsAsync(CancellationToken cancellationToken = default)
        {
            _logger.LogDebug("ItemService: GetAllItemsAsync started.");

            var items = await ItemsWithStock().ToListAsync(cancellationToken);

            _logger.LogInfo($"ItemService: Retrieved {items.Count} items successfully.");
            return items;
        }

        public Task<PagedResultDto<ItemDto, ItemFilterDto>> GetPagedItemsAsync(ItemFilterDto filter)
        {
            var items = ItemsWithStock();

            if (filter.Search?.Trim() is { Length: > 0 } search)
            {
                items = items.Where(item => item.Name.Contains(search) || item.Barcode.Contains(search));
            }

            if (filter.MinPrice is decimal minPrice)
            {
                items = items.Where(item => item.Price >= minPrice);
            }

            if (filter.MaxPrice is decimal maxPrice)
            {
                items = items.Where(item => item.Price <= maxPrice);
            }

            if (filter.CategoryId is Guid categoryId)
            {
                items = items.Where(item => item.CategoryGuid == categoryId);
            }

            if (filter.IsActive is bool isActive)
            {
                items = items.Where(item => item.IsActive == isActive);
            }

            var orderedItems = filter.SortBy switch
            {
                "name" => items.OrderByDirection(item => item.Name, filter.SortOrder),
                "barcode" => items.OrderByDirection(item => item.Barcode, filter.SortOrder),
                "price" => items.OrderByDirection(item => item.Price, filter.SortOrder),
                "stockQuantity" => items.OrderByDirection(item => item.StockQuantity, filter.SortOrder),
                "isActive" => items.OrderByDirection(item => item.IsActive, filter.SortOrder),
                "category.name" => items.OrderByDirection(item => item.Category.Name, filter.SortOrder),
                "notes" => items.OrderByDirection(item => item.Notes, filter.SortOrder),
                _ => items.OrderBy(item => item.Name)
            };

            return orderedItems.ToPagedResultAsync(filter, item => item);
        }

        public async Task<ItemDto> GetItemByIdAsync(Guid id, CancellationToken cancellationToken = default)
        {
            _logger.LogDebug($"ItemService: GetItemByIdAsync started for item ID {id}.");

            var item = await ItemsWithStock(includeCategory: false)
                .FirstOrDefaultAsync(i => i.Id == id, cancellationToken);

            if (item == null)
            {
                _logger.LogWarn($"ItemService: Item with ID {id} was not found.");
                throw new ItemNotFoundException(id);
            }

            _logger.LogInfo($"ItemService: Item with ID {id} retrieved successfully.");
            return item;
        }

        public async Task<ItemDto> CreateItemAsync(CreateItemDto model)
        {
            if (model == null)
            {
                _logger.LogWarn("ItemService: CreateItemAsync received a null model.");
                throw new ArgumentNullException(nameof(model), "بيانات المادة مطلوبة.");
            }

            _logger.LogDebug($"ItemService: CreateItemAsync started for item '{model.Name}' in category ID {model.CategoryGuid}.");

            // لا يُضاف أي سجل جديد ما لم توجد عملة رئيسية واحدة .
            await _currencyService.EnsureExactlyOneMainCurrencyAsync("إضافة المادة", model.CancellationToken);
            await EnsureCategoryCanBeAssignedAsync(model.CategoryGuid, model.IsActive, model.CancellationToken);

            var item = new Item
            {
                Name = model.Name,
                Barcode = model.Barcode.Trim(),
                Price = model.Price.Value,
                IsActive = model.IsActive,
                Notes = model.Notes,
                CategoryGuid = model.CategoryGuid
            };

            await _unitOfWork.Repository<Item>().AddAsync(item, model.CancellationToken);

            var created = await SaveItemAsync(model.CancellationToken) > 0;

            if (created)
            {
                _logger.LogInfo($"ItemService: Item with ID {item.Id} created successfully.");
            }
            else
            {
                _logger.LogWarn($"ItemService: Item '{model.Name}' was not created because no changes were saved.");
            }

            return await GetItemByIdAsync(item.Id, model.CancellationToken);
        }

        public async Task<ItemDto> UpdateItemAsync(Guid id, UpdateItemDto model)
        {
            if (model == null)
            {
                _logger.LogWarn("ItemService: UpdateItemAsync received a null model.");
                throw new ArgumentNullException(nameof(model), "بيانات المادة مطلوبة.");
            }

            _logger.LogDebug($"ItemService: UpdateItemAsync started for item ID {id}.");

            var item = await _unitOfWork.Repository<Item>()
                .Select()
                .FirstOrDefaultAsync(i => i.Id == id, model.CancellationToken);

            if (item == null)
            {
                _logger.LogWarn($"ItemService: Item with ID {id} was not found for update.");
                throw new ItemNotFoundException(id);
            }

            await EnsureCategoryCanBeAssignedAsync(
                model.CategoryGuid, model.IsActive, model.CancellationToken, item.CategoryGuid);

            item.Name = model.Name;
            item.Barcode = model.Barcode.Trim();
            item.Price = model.Price.Value;
            item.IsActive = model.IsActive;
            item.Notes = model.Notes;
            item.CategoryGuid = model.CategoryGuid;

            _unitOfWork.Repository<Item>().Update(item);

            // الحفظ بدون تغيير فعلي لا يُعد فشلاً؛ الأخطاء الحقيقية تُرمى كاستثناءات.
            await SaveItemAsync(model.CancellationToken);

            _logger.LogInfo($"ItemService: Item with ID {item.Id} updated successfully.");
            return await GetItemByIdAsync(item.Id, model.CancellationToken);
        }

        private async Task<int> SaveItemAsync(CancellationToken cancellationToken)
        {
            try
            {
                return await _unitOfWork.SaveChangesAsync(cancellationToken);
            }
            catch (DbUpdateException ex) when (
                ex.InnerException is SqlException { Number: 2601 or 2627 } sql &&
                sql.Message.Contains("IX_Items_Barcode_IsDeleted_DeletedAt"))
            {
                throw new ConflictException("الباركود مستخدم لمادة أخرى.");
            }
        }

        private async Task EnsureCategoryCanBeAssignedAsync(
            Guid categoryGuid,
            bool activateItem,
            CancellationToken cancellationToken,
            Guid? originalCategoryGuid = null)
        {
            _logger.LogDebug($"ItemService: Validating category ID {categoryGuid} for item assignment.");

            var category = await _unitOfWork.Repository<Category>()
                .NoTrackingSelect()
                .Where(c => c.Id == categoryGuid)
                .Select(c => new
                {
                    c.Id,
                    c.IsActive
                })
                .FirstOrDefaultAsync(cancellationToken);

            if (category == null)
            {
                _logger.LogWarn($"ItemService: Category with ID {categoryGuid} was not found or has been deleted.");
                throw new CategoryNotFoundException(categoryGuid);
            }

            if (!category.IsActive && categoryGuid != originalCategoryGuid)
                throw new ConflictException("يجب اختيار صنف فعّال.");

            if (activateItem && !category.IsActive)
            {
                _logger.LogWarn($"ItemService: Cannot activate an item because category with ID {categoryGuid} is inactive.");
                throw new InvalidOperationException(
                    "لا يمكن تفعيل المادة لأن التصنيف المرتبط بها غير فعال. يرجى تفعيل التصنيف أولاً.");
            }
        }

        public async Task<ItemDto> DeleteItemAsync(Guid modelId, CancellationToken cancellationToken = default)
        {
            _logger.LogDebug($"ItemService: DeleteItemAsync started for item ID {modelId}.");

            var item = await _unitOfWork.Repository<Item>()
                .Select()
                .FirstOrDefaultAsync(i => i.Id == modelId, cancellationToken);

            if (item == null)
            {
                _logger.LogWarn($"ItemService: Item with ID {modelId} was not found for deletion.");
                throw new ItemNotFoundException(modelId);
            }
            if (await _unitOfWork.Repository<BillItem>().NoTrackingSelect()
                .AnyAsync(line => line.ItemGuid == modelId && !line.Bill.IsDeleted, cancellationToken))
                throw new ConflictException("لا يمكن حذف المادة لارتباطها بفواتير.");

            var deletedItem = await GetItemByIdAsync(modelId, cancellationToken);

            _unitOfWork.Repository<Item>().Delete(item);

            var deleted = await _unitOfWork.SaveChangesAsync(cancellationToken) > 0;



            if (deleted)
            {
                _logger.LogInfo($"ItemService: Item with ID {modelId} deleted successfully.");
            }
            else
            {
                _logger.LogWarn($"ItemService: Item with ID {modelId} was not deleted because no changes were saved.");
            }
            return deletedItem;
        }
    }
}
