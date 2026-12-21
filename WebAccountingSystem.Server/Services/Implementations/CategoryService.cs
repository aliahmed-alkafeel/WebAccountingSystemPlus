using AccountingSystem.Services.Interfaces;
using AccountingSystem.Repositories.Interfaces;
using AccountingSystem.DTOs;
using AccountingSystem.Entities;
using AccountingSystem.Exceptions.NotFound;
using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using WebAccountingSystem.Server.DTOs;
using WebAccountingSystem.Server.DTOs.CategoryDTOs;
using WebAccountingSystem.Server.Extensions;

namespace AccountingSystem.Services.Implementations
{
    public class CategoryService : ICategoryService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly ILoggerManager _logger;

        public CategoryService(IUnitOfWork unitOfWork, ILoggerManager logger)
        {
            _unitOfWork = unitOfWork;
            _logger = logger;
        }

        public Task<PagedResultDto<CategoryDto, CategoryFilterDto>> GetPagedCategoriesAsync(CategoryFilterDto filter)
        {
            var query = _unitOfWork.Repository<Category>().NoTrackingSelect();

            if (filter.Search?.Trim() is { Length: > 0 } search)
                query = query.Where(category => category.Name.Contains(search));
            if (filter.IsActive is bool isActive)
                query = query.Where(category => category.IsActive == isActive);

            var ordered = filter.Sort switch
            {
                "name_desc" => query.OrderByDescending(category => category.Name),
                "notes_asc" => query.OrderBy(category => category.Notes),
                "notes_desc" => query.OrderByDescending(category => category.Notes),
                _ => query.OrderBy(category => category.Name)
            };

            return ordered.ThenBy(category => category.Id).ToPagedResultAsync(filter, category => new CategoryDto
            {
                Id = category.Id,
                CreatedUserId = category.CreatedById ?? Guid.Empty,
                Name = category.Name,
                IsActive = category.IsActive,
                Notes = category.Notes
            });
        }

        public async Task<List<CategoryDto>> GetAllCategoriesAsync(CancellationToken cancellationToken = default)
        {
            _logger.LogDebug("CategoryService: GetAllCategoriesAsync started.");

            var categories = await _unitOfWork.Repository<Category>()
                .NoTrackingSelect()
                .Select(c => new CategoryDto
                {
                    Id = c.Id,
                    CreatedUserId = c.CreatedById ?? Guid.Empty,
                    Name = c.Name,
                    IsActive = c.IsActive,
                    Notes = c.Notes
                })
                .ToListAsync(cancellationToken);

            _logger.LogInfo($"CategoryService: Retrieved {categories.Count} categories successfully.");
            return categories;
        }

        public async Task<CategoryDto> GetCategoryByIdAsync(Guid id, CancellationToken cancellationToken = default)
        {
            _logger.LogDebug($"CategoryService: GetCategoryByIdAsync started for category ID {id}.");

            var category = await _unitOfWork.Repository<Category>()
                .NoTrackingSelect()
                .Where(c => c.Id == id)
                .Select(c => new CategoryDto
                {
                    Id = c.Id,
                    CreatedUserId = c.CreatedById ?? Guid.Empty,
                    Name = c.Name,
                    IsActive = c.IsActive,
                    Notes = c.Notes
                })
                .FirstOrDefaultAsync(cancellationToken);

            if (category == null)
            {
                _logger.LogWarn($"CategoryService: Category with ID {id} was not found.");
                throw new CategoryNotFoundException(id);
            }

            _logger.LogInfo($"CategoryService: Category with ID {id} retrieved successfully.");
            return category;
        }

        public async Task<CategoryDto> CreateCategoryAsync(CreateCategoryDto model)
        {
            if (model == null)
            {
                _logger.LogWarn("CategoryService: CreateCategoryAsync received a null model.");
                throw new ArgumentNullException(nameof(model), "بيانات التصنيف مطلوبة.");
            }

            _logger.LogDebug($"CategoryService: CreateCategoryAsync started for category '{model.Name}'.");

            var cancellationToken = model.CancellationToken;

            var category = new Category
            {
                Name = model.Name,
                IsActive = model.IsActive,
                Notes = model.Notes
            };

            await _unitOfWork.Repository<Category>().AddAsync(category, cancellationToken);

            var created = await _unitOfWork.SaveChangesAsync(cancellationToken) > 0;

            if (created)
            {
                _logger.LogInfo($"CategoryService: Category with ID {category.Id} created successfully.");
            }
            else
            {
                _logger.LogWarn($"CategoryService: Category '{model.Name}' was not created because no changes were saved.");
            }

            return await GetCategoryByIdAsync(category.Id, cancellationToken);
        }

        public async Task<CategoryDto> UpdateCategoryAsync(Guid id, UpdateCategoryDto model)
        {
            if (model == null)
            {
                _logger.LogWarn("CategoryService: UpdateCategoryAsync received a null model.");
                throw new ArgumentNullException(nameof(model), "بيانات التصنيف مطلوبة.");
            }

            _logger.LogDebug($"CategoryService: UpdateCategoryAsync started for category ID {id}.");

            var cancellationToken = model.CancellationToken;

            var category = await _unitOfWork.Repository<Category>()
                .Select()
                .FirstOrDefaultAsync(c => c.Id == id, cancellationToken);

            if (category == null)
            {
                _logger.LogWarn($"CategoryService: Category with ID {id} was not found for update.");
                throw new CategoryNotFoundException(id);
            }

            category.Name = model.Name;
            category.IsActive = model.IsActive;
            category.Notes = model.Notes;

            _unitOfWork.Repository<Category>().Update(category);

            // عند تعطيل التصنيف، يتم تعطيل جميع المواد المرتبطة به.
            if (!category.IsActive)
            {
                _logger.LogDebug($"CategoryService: Deactivating items related to category ID {category.Id}.");

                var items = await _unitOfWork.Repository<Item>()
                .Select()
                .Where(i => i.CategoryGuid == category.Id)
                .ToListAsync(cancellationToken);

                foreach (var item in items)
                {
                    if (!item.IsActive)
                        continue;

                    item.IsActive = false;

                    _unitOfWork.Repository<Item>().Update(item);
                }
            }
            await _unitOfWork.SaveChangesAsync(cancellationToken);

            _logger.LogInfo($"CategoryService: Category with ID {category.Id} updated successfully.");
            return await GetCategoryByIdAsync(category.Id, cancellationToken);
        }

        public async Task<CategoryDto> DeleteCategoryAsync(Guid modelId, CancellationToken cancellationToken = default)
        {
            _logger.LogDebug($"CategoryService: DeleteCategoryAsync started for category ID {modelId}.");

            var category = await _unitOfWork.Repository<Category>()
                .Select()
                .FirstOrDefaultAsync(c => c.Id == modelId, cancellationToken);

            if (category == null)
            {
                _logger.LogWarn($"CategoryService: Category with ID {modelId} was not found for deletion.");
                throw new CategoryNotFoundException(modelId);
            }

            var hasRelatedItems = await _unitOfWork.Repository<Item>()
                .NoTrackingSelect()
                .AnyAsync(i => i.CategoryGuid == modelId, cancellationToken);

            if (hasRelatedItems)
            {
                _logger.LogWarn($"CategoryService: Category with ID {modelId} cannot be deleted because it has related items.");
                throw new InvalidOperationException("لا يمكن حذف تصنيف لديه مواد مرتبطة به.");
            }

            var deletedCategory = await GetCategoryByIdAsync(modelId, cancellationToken);

            _unitOfWork.Repository<Category>().Delete(category);

            var deleted = await _unitOfWork.SaveChangesAsync(cancellationToken) > 0;

            if (deleted)
            {
                _logger.LogInfo($"CategoryService: Category with ID {modelId} deleted successfully.");
            }
            else
            {
                _logger.LogWarn($"CategoryService: Category with ID {modelId} was not deleted because no changes were saved.");
            }

            return deletedCategory;
        }
    }
}
