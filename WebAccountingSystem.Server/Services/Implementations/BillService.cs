using AccountingSystem.DTOs;
using AccountingSystem.Entities;
using AccountingSystem.Exceptions.NotFound;
using AccountingSystem.Repositories.Interfaces;
using AccountingSystem.Services.Interfaces;
using Data.Repositories.Interfaces;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using WebAccountingSystem.Server.DTOs;
using WebAccountingSystem.Server.DTOs.BillDTOs;
using WebAccountingSystem.Server.Exceptions;
using WebAccountingSystem.Server.Extensions;

namespace AccountingSystem.Services.Implementations
{
    public class BillService : IBillService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly ICurrencyService _currencyService;
        private readonly ILoggerManager _logger;

        public BillService(
            IUnitOfWork unitOfWork,
            ICurrencyService currencyService,
            ILoggerManager logger)
        {
            _unitOfWork = unitOfWork;
            _currencyService = currencyService;
            _logger = logger;
        }

        public Task<PagedResultDto<BillDto, BillFilterDto>> GetPagedBillsAsync(BillFilterDto filter)
        {
            var query = _unitOfWork.Repository<Bill>().NoTrackingSelect();

            if (filter.Search?.Trim() is { Length: > 0 } search)
            {
                query = int.TryParse(search, out var billNumber)
                    ? query.Where(bill => bill.BillNumber == billNumber || bill.AccountTree.AccountName.Contains(search))
                    : query.Where(bill => bill.AccountTree.AccountName.Contains(search));
            }

            if (filter.BillType?.Trim() is { Length: > 0 } billType)
                query = query.Where(bill => bill.BillType.Contains(billType));
            if (filter.FromDate?.Date is DateTime fromDate)
                query = query.Where(bill => bill.Date >= fromDate);
            if (filter.ToDate?.Date is DateTime toDate && toDate < DateTime.MaxValue.Date)
            {
                var dayAfter = toDate.AddDays(1);
                query = query.Where(bill => bill.Date < dayAfter);
            }

            var employees = _unitOfWork.Repository<Employee>().NoTrackingSelect(DeletedStatus.All);

            var bills = query.Select(bill => new BillDto
            {
                Id = bill.Id,
                CreatedUserId = bill.CreatedById ?? Guid.Empty,
                CreatedUserName = employees.Where(employee => employee.Id == bill.CreatedById)
                    .Select(employee => employee.UserName).FirstOrDefault(),
                BillNumber = bill.BillNumber,
                BillType = bill.BillType,
                Date = bill.Date,
                Notes = bill.Notes,
                CurrencyEqualValue = bill.CurrencyEqualValue,
                TotalAmount = bill.BillItems
                    .Where(line => !line.IsDeleted)
                    .Sum(line => (decimal?)(line.Qty * line.Price)) ?? 0m,
                Currency = new CurrencyDto
                {
                    Id = bill.Currency.Id,
                    CreatedUserId = bill.Currency.CreatedById ?? Guid.Empty,
                    CurrencySymbol = bill.Currency.CurrencySymbol
                },
                AccountTree = new AccountsTreeDto
                {
                    Id = bill.AccountTree.Id,
                    CreatedUserId = bill.AccountTree.CreatedById ?? Guid.Empty,
                    AccountCode = bill.AccountTree.AccountCode,
                    AccountName = bill.AccountTree.AccountName
                }
            });

            var ordered = filter.SortBy switch
            {
                "billNumber" => bills.OrderByDirection(bill => bill.BillNumber, filter.SortOrder),
                "billType" => bills.OrderByDirection(bill => bill.BillType, filter.SortOrder),
                "accountTree.accountName" => bills.OrderByDirection(bill => bill.AccountTree.AccountName, filter.SortOrder),
                "date" => bills.OrderByDirection(bill => bill.Date, filter.SortOrder),
                "totalAmount" => bills.OrderByDirection(bill => bill.TotalAmount, filter.SortOrder),
                "currency.currencySymbol" => bills.OrderByDirection(bill => bill.Currency.CurrencySymbol, filter.SortOrder),
                "currencyEqualValue" => bills.OrderByDirection(bill => bill.CurrencyEqualValue, filter.SortOrder),
                "createdUserName" => bills.OrderByDirection(bill => bill.CreatedUserName, filter.SortOrder),
                "notes" => bills.OrderByDirection(bill => bill.Notes, filter.SortOrder),
                _ => bills.OrderByDescending(bill => bill.Date)
            };

            return ordered.ToPagedResultAsync(filter, bill => bill);
        }

        public async Task<List<BillDto>> GetAllBillsAsync(CancellationToken cancellationToken = default)
        {
            _logger.LogDebug("BillService: GetAllBillsAsync started.");

            var query = _unitOfWork.Repository<Bill>().NoTrackingSelect().OrderByDescending(b => b.Date);
            var bills = await BillHeaders(query).ToListAsync(cancellationToken);

            _logger.LogInfo($"BillService: Retrieved {bills.Count} bills successfully.");
            return bills;
        }

        private IQueryable<BillDto> BillHeaders(IQueryable<Bill> query)
        {
            var employees = _unitOfWork.Repository<Employee>().NoTrackingSelect(DeletedStatus.All);

            return query
                .Select(b => new BillDto
                {
                    Id = b.Id,
                    CreatedUserId = b.CreatedById ?? Guid.Empty,
                    CreatedUserName = employees.Where(employee => employee.Id == b.CreatedById)
                        .Select(employee => employee.UserName).FirstOrDefault(),
                    BillNumber = b.BillNumber,
                    BillType = b.BillType,
                    AccountTreeGuid = b.AccountTreeGuid,
                    CurrencyGuid = b.CurrencyGuid,
                    CurrencyEqualValue = b.CurrencyEqualValue,
                    Date = b.Date,
                    Notes = b.Notes,
                    AccountTree = new AccountsTreeDto
                    {
                        Id = b.AccountTree.Id,
                        CreatedUserId = b.AccountTree.CreatedById ?? Guid.Empty,
                        AccountCode = b.AccountTree.AccountCode,
                        AccountName = b.AccountTree.AccountName
                    },
                    Currency = new CurrencyDto
                    {
                        Id = b.Currency.Id,
                        CreatedUserId = b.Currency.CreatedById ?? Guid.Empty,
                        CurrencyName = b.Currency.CurrencyName,
                        CurrencySymbol = b.Currency.CurrencySymbol
                    }
                });
        }

        private async Task<BillDto?> GetBillDetailsAsync(IQueryable<Bill> query, CancellationToken cancellationToken)
        {
            var bill = await BillHeaders(query).FirstOrDefaultAsync(cancellationToken);
            if (bill == null) return null;

            bill.BillItems = await GetBillItemsAsync(bill.Id, cancellationToken);
            bill.TotalAmount = bill.BillItems.Sum(line => line.Qty * line.Price);
            return bill;
        }

        public async Task<BillDto> GetBillByIdAsync(Guid id, CancellationToken cancellationToken = default)
        {
            var query = _unitOfWork.Repository<Bill>().NoTrackingSelect().Where(b => b.Id == id);
            var bill = await GetBillDetailsAsync(query, cancellationToken);
            if (bill == null)
            {
                _logger.LogWarn($"BillService: Bill with ID {id} was not found.");
                throw new BillNotFoundException(id);
            }

            _logger.LogInfo($"BillService: Bill with ID {id} retrieved successfully.");
            return bill;
        }

        public Task<BillDto?> GetBillByNumberAsync(int billNumber, CancellationToken cancellationToken = default)
        {
            if (billNumber <= 0)
                throw new ArgumentException("رقم الفاتورة مطلوب.", nameof(billNumber));

            var query = _unitOfWork.Repository<Bill>().NoTrackingSelect().Where(b => b.BillNumber == billNumber);
            return GetBillDetailsAsync(query, cancellationToken);
        }

        public async Task<BillDto?> BrowseBillsAsync(Guid? currentId, bool next, CancellationToken cancellationToken = default)
        {
            var bills = _unitOfWork.Repository<Bill>().NoTrackingSelect();
            var positions = bills.Select(b => new
            {
                Bill = b,
                Created = b.CreatedAt ?? DateTime.MinValue,
                b.BillNumber
            });

            var current = currentId == null ? null : await positions
                .Where(p => p.Bill.Id == currentId)
                .Select(p => new { p.Created, p.BillNumber })
                .FirstOrDefaultAsync(cancellationToken);

            if (current == null)
            {
                var latest = bills.OrderByDescending(b => b.CreatedAt).ThenByDescending(b => b.BillNumber);
                return await GetBillDetailsAsync(latest, cancellationToken);
            }

            // Put the wrapped portion last so the opposite end is selected only at the boundary.
            var ordered = next
                ? positions.OrderBy(p => p.Created < current.Created ||
                    (p.Created == current.Created && p.BillNumber <= current.BillNumber))
                    .ThenBy(p => p.Created).ThenBy(p => p.BillNumber)
                : positions.OrderBy(p => p.Created > current.Created ||
                    (p.Created == current.Created && p.BillNumber >= current.BillNumber))
                    .ThenByDescending(p => p.Created).ThenByDescending(p => p.BillNumber);

            return await GetBillDetailsAsync(ordered.Select(p => p.Bill), cancellationToken);
        }

        private async Task<List<BillItemDto>> GetBillItemsAsync(Guid billId, CancellationToken cancellationToken = default)
        {
            _logger.LogDebug($"BillService: GetBillItemsAsync started for bill ID {billId}.");

            var billItems = await _unitOfWork.Repository<BillItem>()
                .NoTrackingSelect()
                .Where(bi => bi.BillGuid == billId)
                .Select(bi => new BillItemDto
                {
                    Id = bi.Id,
                    CreatedUserId = bi.CreatedById ?? Guid.Empty,
                    BillGuid = bi.BillGuid,
                    ItemGuid = bi.ItemGuid,
                    Qty = bi.Qty,
                    Price = bi.Price,
                    Notes = bi.Notes,
                    Item = new ItemDto
                    {
                        Id = bi.Item.Id,
                        CreatedUserId = bi.Item.CreatedById ?? Guid.Empty,
                        Name = bi.Item.Name,
                        Barcode = bi.Item.Barcode,
                        StockQuantity = bi.Item.BillItems
                            .Where(line => !line.IsDeleted && !line.Bill.IsDeleted)
                            .Sum(line => line.Bill.BillType == BillType.In ? line.Qty :
                                         line.Bill.BillType == BillType.Out ? -line.Qty : 0)
                    }
                })
                .ToListAsync(cancellationToken);

            _logger.LogDebug($"BillService: Retrieved {billItems.Count} items for bill ID {billId}.");
            return billItems;
        }

        public async Task<int> GetNextBillNumberAsync(CancellationToken cancellationToken = default)
        {
            var lastNumber = await _unitOfWork.Repository<Bill>()
                .NoTrackingSelect()
                .Where(b => b.BillNumber > 0)
                .MaxAsync(b => (int?)b.BillNumber, cancellationToken) ?? 0;

            if (lastNumber == int.MaxValue)
                throw new ConflictException("بلغ ترقيم الفواتير الحد الأقصى. أدخل رقمًا متاحًا يدويًا.");

            return lastNumber + 1;
        }

        public async Task<BillDto> CreateBillAsync(CreateBillDto model)
        {
            if (model == null)
            {
                _logger.LogWarn("BillService: CreateBillAsync received a null model.");
                throw new ArgumentNullException(nameof(model), "بيانات الفاتورة مطلوبة.");
            }

            if (model.BillItems == null)
            {
                _logger.LogWarn("BillService: CreateBillAsync received a model without bill items.");
                throw new ArgumentException("تفاصيل الفاتورة مطلوبة.", nameof(model));
            }

            _logger.LogDebug(
                $"BillService: CreateBillAsync started for bill type '{model.BillType}', " +
                $"currency ID {model.CurrencyGuid}, account tree ID {model.AccountTreeGuid}, " +
                $"with {model.BillItems.Count} items.");

            await _currencyService.EnsureExactlyOneMainCurrencyAsync("إضافة الفاتورة", model.CancellationToken);
            await _currencyService.GetCurrencyWithValidExchangeRateAsync(
                model.CurrencyGuid, model.CurrencyEqualValue, model.CancellationToken);
            await ValidateBillItemsAsync(model.BillItems.Select(i => (i.ItemGuid, false)), model.CancellationToken);
            await ValidateStockAsync(
                model.BillItems.Select(i => (i.ItemGuid, GetStockEffect(model.BillType, i.Qty))),
                model.CancellationToken);

            await _unitOfWork.ValidateActiveLeafAsync(model.AccountTreeGuid, model.CancellationToken);

            var bill = new Bill
            {
                BillNumber = model.BillNumber ?? await GetNextBillNumberAsync(model.CancellationToken),
                BillType = model.BillType,
                AccountTreeGuid = model.AccountTreeGuid,
                CurrencyGuid = model.CurrencyGuid,
                CurrencyEqualValue = model.CurrencyEqualValue,
                Date = model.Date,
                Notes = model.Notes
            };

            await _unitOfWork.Repository<Bill>().AddAsync(bill, model.CancellationToken);

            foreach (var item in model.BillItems)
            {
                await _unitOfWork.Repository<BillItem>().AddAsync(new BillItem
                {
                    BillGuid = bill.Id,
                    ItemGuid = item.ItemGuid,
                    Qty = item.Qty,
                    Price = item.Price,
                    Notes = item.Notes
                }, model.CancellationToken);
            }

            var created = await SaveBillAsync(model.CancellationToken) > 0;

            if (created)
            {
                _logger.LogInfo(
                    $"BillService: Bill with ID {bill.Id} and number {bill.BillNumber} created successfully.");
            }
            else
            {
                _logger.LogWarn($"BillService: Bill with number {bill.BillNumber} was not created because no changes were saved.");
            }

            return await GetBillByIdAsync(bill.Id, model.CancellationToken);
        }

        public async Task<BillDto> UpdateBillAsync(Guid id, UpdateBillDto model)
        {
            if (model == null)
            {
                _logger.LogWarn("BillService: UpdateBillAsync received a null model.");
                throw new ArgumentNullException(nameof(model), "بيانات الفاتورة مطلوبة.");
            }

            if (model.BillItems == null)
            {
                _logger.LogWarn($"BillService: UpdateBillAsync received a model without bill items for bill ID {id}.");
                throw new ArgumentException("تفاصيل الفاتورة مطلوبة.", nameof(model));
            }

            _logger.LogDebug(
                $"BillService: UpdateBillAsync started for bill ID {id} with {model.BillItems.Count} items.");

            var bill = await _unitOfWork.Repository<Bill>()
                .Select()
                .Include(b => b.BillItems)
                .FirstOrDefaultAsync(b => b.Id == id, model.CancellationToken);

            if (bill == null)
            {
                _logger.LogWarn($"BillService: Bill with ID {id} was not found for update.");
                throw new BillNotFoundException(id);
            }

            await _currencyService.GetCurrencyWithValidExchangeRateAsync(
                model.CurrencyGuid, model.CurrencyEqualValue, model.CancellationToken, bill.CurrencyGuid);

            var existingItems = bill.BillItems.Where(i => !i.IsDeleted).ToDictionary(i => i.Id);
            await ValidateBillItemsAsync(model.BillItems.Select(i =>
                (i.ItemGuid, existingItems.TryGetValue(i.Id, out var line) && line.ItemGuid == i.ItemGuid)),
                model.CancellationToken);

            var oldEffects = existingItems.Values
                .Select(i => (i.ItemGuid, -GetStockEffect(bill.BillType, i.Qty)));
            var newEffects = model.BillItems
                .Select(i => (i.ItemGuid, GetStockEffect(model.BillType, i.Qty)));

            await ValidateStockAsync(oldEffects.Concat(newEffects), model.CancellationToken);
            await _unitOfWork.ValidateActiveLeafAsync(model.AccountTreeGuid, model.CancellationToken, bill.AccountTreeGuid);
            bill.BillNumber = model.BillNumber;
            bill.BillType = model.BillType;
            bill.AccountTreeGuid = model.AccountTreeGuid;
            bill.CurrencyGuid = model.CurrencyGuid;
            bill.CurrencyEqualValue = model.CurrencyEqualValue;
            bill.Date = model.Date;
            bill.Notes = model.Notes;

            var incomingIds = new HashSet<Guid>(
                model.BillItems
                    .Where(bi => bi.Id != Guid.Empty)
                    .Select(bi => bi.Id));

            foreach (var oldItem in existingItems.Values.Where(
                bi => !incomingIds.Contains(bi.Id)))
            {
                _logger.LogDebug($"BillService: Removing bill item with ID {oldItem.Id} from bill ID {bill.Id}.");
                _unitOfWork.Repository<BillItem>().Delete(oldItem);
            }

            foreach (var item in model.BillItems)
            {
                existingItems.TryGetValue(item.Id, out var existingItem);

                if (item.Id != Guid.Empty && existingItem == null)
                {
                    _logger.LogWarn($"BillService: Bill item with ID {item.Id} was not found within bill ID {id}.");
                    throw new BillItemNotFoundException(item.Id);
                }

                if (existingItem != null)
                {
                    existingItem.ItemGuid = item.ItemGuid;
                    existingItem.Qty = item.Qty;
                    existingItem.Price = item.Price;
                    existingItem.Notes = item.Notes;
                }
                else
                {
                    await _unitOfWork.Repository<BillItem>().AddAsync(new BillItem
                    {
                        BillGuid = bill.Id,
                        ItemGuid = item.ItemGuid,
                        Qty = item.Qty,
                        Price = item.Price,
                        Notes = item.Notes
                    }, model.CancellationToken);
                }
            }

            _unitOfWork.Repository<Bill>().Update(bill);

            await SaveBillAsync(model.CancellationToken);

            _logger.LogInfo($"BillService: Bill with ID {bill.Id} updated successfully.");
            return await GetBillByIdAsync(bill.Id, model.CancellationToken);
        }

        private async Task<int> SaveBillAsync(CancellationToken cancellationToken)
        {
            try
            {
                return await _unitOfWork.SaveChangesAsync(cancellationToken);
            }
            catch (DbUpdateException ex) when (
                ex.InnerException is SqlException { Number: 2601 or 2627 } sql &&
                sql.Message.Contains("IX_Bills_BillNumber_IsDeleted_DeletedAt"))
            {
                throw new ConflictException("رقم الفاتورة مستخدم بالفعل. اختر رقمًا آخر.");
            }
        }

        public async Task<BillDto> DeleteBillAsync(Guid modelId, CancellationToken cancellationToken = default)
        {
            _logger.LogDebug($"BillService: DeleteBillAsync started for bill ID {modelId}.");

            var bill = await _unitOfWork.Repository<Bill>()
                .Select()
                .Include(b => b.BillItems)
                .FirstOrDefaultAsync(b => b.Id == modelId, cancellationToken);

            if (bill == null)
            {
                _logger.LogWarn($"BillService: Bill with ID {modelId} was not found for deletion.");
                throw new BillNotFoundException(modelId);
            }
            await ValidateStockAsync(
            bill.BillItems
                .Where(i => !i.IsDeleted)
                .Select(i => (i.ItemGuid, -GetStockEffect(bill.BillType, i.Qty)))
                ,cancellationToken);
            foreach (var item in bill.BillItems.ToList())
            {
                _logger.LogDebug($"BillService: Deleting item with ID {item.Id} from bill ID {modelId}.");
                _unitOfWork.Repository<BillItem>().Delete(item);
            }

            var deletedBill = await GetBillByIdAsync(modelId, cancellationToken);

            _unitOfWork.Repository<Bill>().Delete(bill);

            var deleted = await _unitOfWork.SaveChangesAsync(cancellationToken) > 0;

            if (deleted)
            {
                _logger.LogInfo($"BillService: Bill with ID {modelId} deleted successfully.");
            }
            else
            {
                _logger.LogWarn($"BillService: Bill with ID {modelId} was not deleted because no changes were saved.");
            }

            return deletedBill;
        }

        private static int GetStockEffect(string type, int qty)
        {
            return type switch
            {
                BillType.In => qty,
                BillType.Out => -qty,
                _ => throw new ArgumentException("نوع الفاتورة غير صالح.")
            };
        }

        private async Task ValidateBillItemsAsync(
            IEnumerable<(Guid ItemGuid, bool Retained)> lines,
            CancellationToken cancellationToken)
        {
            var ids = lines.Select(line => line.ItemGuid).Distinct().ToArray();
            var items = await _unitOfWork.Repository<Item>().NoTrackingSelect()
                .Where(item => ids.Contains(item.Id) && !item.Category.IsDeleted)
                .Select(item => new { item.Id, Active = item.IsActive && item.Category.IsActive })
                .ToDictionaryAsync(item => item.Id, item => item.Active, cancellationToken);

            foreach (var line in lines)
            {
                if (!items.TryGetValue(line.ItemGuid, out var active))
                    throw new ItemNotFoundException(line.ItemGuid);

                if (!active && !line.Retained)
                    throw new ConflictException("يجب اختيار مادة فعّالة من صنف فعّال.");
            }
        }

        private async Task ValidateStockAsync(
            IEnumerable<(Guid ItemGuid, int Delta)> changes,
            CancellationToken cancellationToken)
        {
            var deductions = changes.GroupBy(change => change.ItemGuid)
                .Select(group => new { ItemGuid = group.Key, Qty = -group.Sum(change => (long)change.Delta) })
                .Where(change => change.Qty > 0)
                .ToList();

            if (deductions.Count == 0) return;

            var ids = deductions.Select(change => change.ItemGuid).ToArray();
            var stock = await _unitOfWork.Repository<Item>().NoTrackingSelect()
                .Where(item => ids.Contains(item.Id))
                .Select(item => new
                {
                    item.Id,
                    item.Name,
                    StockQuantity = item.BillItems
                        .Where(line => !line.IsDeleted && !line.Bill.IsDeleted)
                        .Sum(line => line.Bill.BillType == BillType.In ? line.Qty :
                                     line.Bill.BillType == BillType.Out ? -line.Qty : 0)
                })
                .ToDictionaryAsync(item => item.Id, cancellationToken);

            foreach (var change in deductions)
            {
                if (!stock.TryGetValue(change.ItemGuid, out var item))
                    throw new ItemNotFoundException(change.ItemGuid);

                if (item.StockQuantity < change.Qty)
                {
                    throw new ConflictException(
                        $"المخزون غير كافٍ للمادة ({item.Name}). " +
                        $"المتوفر: {item.StockQuantity}، " +
                        $"المطلوب خصمه: {change.Qty}.");
                }
            }
        }
    }
}
