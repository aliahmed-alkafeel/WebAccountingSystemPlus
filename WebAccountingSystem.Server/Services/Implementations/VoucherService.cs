
using AccountingSystem.DTOs;
using AccountingSystem.Entities;
using AccountingSystem.Exceptions.NotFound;
using AccountingSystem.Repositories.Interfaces;
using AccountingSystem.Services.Interfaces;
using Data.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using WebAccountingSystem.Server.DTOs;
using WebAccountingSystem.Server.DTOs.VouchersDTOs;
using WebAccountingSystem.Server.Exceptions;
using WebAccountingSystem.Server.Extensions;

namespace AccountingSystem.Services.Implementations
{
    public class VoucherService : IVoucherService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly ICurrencyService _currencyService;
        private readonly ILoggerManager _logger;

        public VoucherService(
            IUnitOfWork unitOfWork,
            ICurrencyService currencyService,
            ILoggerManager logger)
        {
            _unitOfWork = unitOfWork;
            _currencyService = currencyService;
            _logger = logger;
        }

        public Task<PagedResultDto<VoucherDto, VoucherFilterDto>> GetPagedVouchersAsync(VoucherFilterDto filter)
        {
            var query = _unitOfWork.Repository<Voucher>().NoTrackingSelect();

            if (filter.Search?.Trim() is { Length: > 0 } search)
                query = query.Where(voucher => voucher.VoucherNumber.Contains(search) || voucher.AccountTree.AccountName.Contains(search));
            if (filter.VoucherType?.Trim() is { Length: > 0 } voucherType)
                query = query.Where(voucher => voucher.VoucherType.Contains(voucherType));
            if (filter.MinAmount is int minAmount)
                query = query.Where(voucher => voucher.Amount >= minAmount);
            if (filter.FromDate?.Date is DateTime fromDate)
                query = query.Where(voucher => voucher.Date >= fromDate);
            if (filter.ToDate?.Date is DateTime toDate && toDate < DateTime.MaxValue.Date)
            {
                var dayAfter = toDate.AddDays(1);
                query = query.Where(voucher => voucher.Date < dayAfter);
            }

            var employees = _unitOfWork.Repository<Employee>().NoTrackingSelect(DeletedStatus.All);

            var vouchers = query.Select(voucher => new VoucherDto
            {
                Id = voucher.Id,
                CreatedUserId = voucher.CreatedById ?? Guid.Empty,
                CreatedUserName = employees.Where(employee => employee.Id == voucher.CreatedById)
                    .Select(employee => employee.UserName).FirstOrDefault(),
                VoucherNumber = voucher.VoucherNumber,
                VoucherType = voucher.VoucherType,
                Date = voucher.Date,
                Amount = voucher.Amount,
                CurrencyEqualValue = voucher.CurrencyEqualValue,
                Notes = voucher.Notes,
                AccountTree = new AccountsTreeDto
                {
                    Id = voucher.AccountTree.Id,
                    CreatedUserId = voucher.AccountTree.CreatedById ?? Guid.Empty,
                    AccountName = voucher.AccountTree.AccountName
                },
                Currency = new CurrencyDto
                {
                    Id = voucher.Currency.Id,
                    CreatedUserId = voucher.Currency.CreatedById ?? Guid.Empty,
                    CurrencyName = voucher.Currency.CurrencyName,
                    CurrencySymbol = voucher.Currency.CurrencySymbol
                }
            });

            var ordered = filter.SortBy switch
            {
                "voucherNumber" => vouchers.OrderByDirection(voucher => voucher.VoucherNumber, filter.SortOrder),
                "voucherType" => vouchers.OrderByDirection(voucher => voucher.VoucherType, filter.SortOrder),
                "accountTree.accountName" => vouchers.OrderByDirection(voucher => voucher.AccountTree.AccountName, filter.SortOrder),
                "date" => vouchers.OrderByDirection(voucher => voucher.Date, filter.SortOrder),
                "amount" => vouchers.OrderByDirection(voucher => voucher.Amount, filter.SortOrder),
                "currency.currencySymbol" => vouchers.OrderByDirection(voucher => voucher.Currency.CurrencySymbol, filter.SortOrder),
                "currencyEqualValue" => vouchers.OrderByDirection(voucher => voucher.CurrencyEqualValue, filter.SortOrder),
                "createdUserName" => vouchers.OrderByDirection(voucher => voucher.CreatedUserName, filter.SortOrder),
                "notes" => vouchers.OrderByDirection(voucher => voucher.Notes, filter.SortOrder),
                _ => vouchers.OrderByDescending(voucher => voucher.Date)
            };

            return ordered.ToPagedResultAsync(filter, voucher => voucher);
        }

        public async Task<List<VoucherDto>> GetAllVouchersAsync(CancellationToken cancellationToken = default)
        {
            _logger.LogDebug("VoucherService: GetAllVouchersAsync started.");

            var employees = _unitOfWork.Repository<Employee>().NoTrackingSelect(DeletedStatus.All);
            var vouchers = await _unitOfWork.Repository<Voucher>()
                .NoTrackingSelect()
                .OrderByDescending(v => v.Date)
                .Select(v => new VoucherDto
                {
                    Id = v.Id,
                    CreatedUserId = v.CreatedById ?? Guid.Empty,
                    CreatedUserName = employees.Where(employee => employee.Id == v.CreatedById)
                        .Select(employee => employee.UserName).FirstOrDefault(),
                    VoucherNumber = v.VoucherNumber,
                    VoucherType = v.VoucherType,
                    AccountTreeGuid = v.AccountTreeGuid,
                    Amount = v.Amount,
                    CurrencyGuid = v.CurrencyGuid,
                    CurrencyEqualValue = v.CurrencyEqualValue,
                    Date = v.Date,
                    Notes = v.Notes,
                    AccountTree = new AccountsTreeDto
                    {
                        Id = v.AccountTree.Id,
                        CreatedUserId = v.AccountTree.CreatedById ?? Guid.Empty,
                        AccountCode = v.AccountTree.AccountCode,
                        AccountName = v.AccountTree.AccountName
                    },
                    Currency = new CurrencyDto
                    {
                        Id = v.Currency.Id,
                        CreatedUserId = v.Currency.CreatedById ?? Guid.Empty,
                        CurrencyName = v.Currency.CurrencyName,
                        CurrencySymbol = v.Currency.CurrencySymbol
                    }
                })
                .ToListAsync(cancellationToken);

            _logger.LogInfo($"VoucherService: Retrieved {vouchers.Count} vouchers successfully.");
            return vouchers;
        }

        public async Task<VoucherDto> GetVoucherByIdAsync(Guid id, CancellationToken cancellationToken = default)
        {
            _logger.LogDebug($"VoucherService: GetVoucherByIdAsync started for voucher ID {id}.");

            var employees = _unitOfWork.Repository<Employee>().NoTrackingSelect(DeletedStatus.All);
            var voucher = await _unitOfWork.Repository<Voucher>()
                .NoTrackingSelect()
                .Where(v => v.Id == id)
                .Select(v => new VoucherDto
                {
                    Id = v.Id,
                    CreatedUserId = v.CreatedById ?? Guid.Empty,
                    CreatedUserName = employees.Where(employee => employee.Id == v.CreatedById)
                        .Select(employee => employee.UserName).FirstOrDefault(),
                    VoucherNumber = v.VoucherNumber,
                    VoucherType = v.VoucherType,
                    AccountTreeGuid = v.AccountTreeGuid,
                    Amount = v.Amount,
                    CurrencyGuid = v.CurrencyGuid,
                    CurrencyEqualValue = v.CurrencyEqualValue,
                    Date = v.Date,
                    Notes = v.Notes
                })
                .FirstOrDefaultAsync(cancellationToken);

            if (voucher == null)
            {
                _logger.LogWarn($"VoucherService: Voucher with ID {id} was not found.");
                throw new VoucherNotFoundException(id);
            }

            _logger.LogInfo($"VoucherService: Voucher with ID {id} retrieved successfully.");
            return voucher;
        }

        public async Task<VoucherDto> CreateVoucherAsync(CreateVoucherDto model)
        {
            if (model == null)
            {
                _logger.LogWarn("VoucherService: CreateVoucherAsync received a null model.");
                throw new ArgumentNullException(nameof(model), "بيانات السند مطلوبة");
            }

            _logger.LogDebug(
                $"VoucherService: CreateVoucherAsync started for voucher type '{model.VoucherType}', " +
                $"amount {model.Amount}, currency ID {model.CurrencyGuid}, account tree ID {model.AccountTreeGuid}.");

            await _currencyService.EnsureExactlyOneMainCurrencyAsync("إضافة السند", model.CancellationToken);

            var currency = await _currencyService.GetCurrencyWithValidExchangeRateAsync(
                model.CurrencyGuid, model.CurrencyEqualValue, model.CancellationToken);

            if (currency.CurrencyEqual <= 0)
            {
                _logger.LogWarn($"VoucherService: Currency with ID {currency.Id} has an invalid conversion value of {currency.CurrencyEqual}.");
                throw new InvalidOperationException(
                    "قيمة تحويل العملة يجب أن تكون أكبر من صفر");
            }
            var voucherNumber = await GenerateVoucherNumberAsync(
            model.VoucherType,
            model.CancellationToken
            );
            if (model.AccountTreeGuid == null) throw new ConflictException("معرف الحساب غير مرفق");
            await _unitOfWork.ValidateActiveLeafAsync(model.AccountTreeGuid.Value, model.CancellationToken);

            var voucher = new Voucher
            {
                VoucherNumber = voucherNumber,
                VoucherType = model.VoucherType,
                AccountTreeGuid = model.AccountTreeGuid.Value,
                Amount = model.Amount.Value,
                CurrencyGuid = model.CurrencyGuid,
                CurrencyEqualValue = model.CurrencyEqualValue,
                Date = model.Date,
                Notes = model.Notes
            };

            await _unitOfWork.Repository<Voucher>().AddAsync(voucher, model.CancellationToken);

            var created = await _unitOfWork.SaveChangesAsync(model.CancellationToken) > 0;

            if (created)
            {
                _logger.LogInfo(
                    $"VoucherService: Voucher with ID {voucher.Id} and number '{voucher.VoucherNumber}' created successfully.");
            }
            else
            {
                _logger.LogWarn($"VoucherService: Voucher with number '{voucher.VoucherNumber}' was not created because no changes were saved.");
            }

            return await GetVoucherByIdAsync(voucher.Id, model.CancellationToken);
        }

        public async Task<VoucherDto> UpdateVoucherAsync(Guid id, UpdateVoucherDto model)
        {
            if (model == null)
            {
                _logger.LogWarn("VoucherService: UpdateVoucherAsync received a null model.");
                throw new ArgumentNullException(nameof(model), "بيانات السند مطلوبة.");
            }

            _logger.LogDebug($"VoucherService: UpdateVoucherAsync started for voucher ID {id}.");

            var voucher = await _unitOfWork.Repository<Voucher>()
                .Select()
                .FirstOrDefaultAsync(v => v.Id == id, model.CancellationToken);

            if (voucher == null)
            {
                _logger.LogWarn($"VoucherService: Voucher with ID {id} was not found for update.");
                throw new VoucherNotFoundException(id);
            }
            if (model.AccountTreeGuid == null) throw new ConflictException("معرف الحساب غير مرفق");
            await _currencyService.GetCurrencyWithValidExchangeRateAsync(
                model.CurrencyGuid, model.CurrencyEqualValue, model.CancellationToken, voucher.CurrencyGuid);
            await _unitOfWork.ValidateActiveLeafAsync(model.AccountTreeGuid.Value, model.CancellationToken, voucher.AccountTreeGuid);

            voucher.VoucherNumber = voucher.VoucherType != model.VoucherType
                ? await GenerateVoucherNumberAsync(model.VoucherType, model.CancellationToken)
                : model.VoucherNumber;
            voucher.VoucherType = model.VoucherType;
            voucher.AccountTreeGuid = model.AccountTreeGuid.Value;
            voucher.Amount = model.Amount.Value;
            voucher.CurrencyGuid = model.CurrencyGuid;
            voucher.CurrencyEqualValue = model.CurrencyEqualValue;
            voucher.Date = model.Date;
            voucher.Notes = model.Notes;

            _unitOfWork.Repository<Voucher>().Update(voucher);
            await _unitOfWork.SaveChangesAsync(model.CancellationToken);

            _logger.LogInfo($"VoucherService: Voucher with ID {voucher.Id} updated successfully.");
            return await GetVoucherByIdAsync(voucher.Id, model.CancellationToken);
        }


        public async Task<VoucherDto> DeleteVoucherAsync(Guid modelId, CancellationToken cancellationToken = default)
        {
            _logger.LogDebug($"VoucherService: DeleteVoucherAsync started for voucher ID {modelId}.");

            var voucher = await _unitOfWork.Repository<Voucher>()
                .Select()
                .FirstOrDefaultAsync(v => v.Id == modelId, cancellationToken);

            if (voucher == null)
            {
                _logger.LogWarn($"VoucherService: Voucher with ID {modelId} was not found for deletion.");
                throw new VoucherNotFoundException(modelId);
            }

            var deletedVoucher = await GetVoucherByIdAsync(modelId, cancellationToken);

            _unitOfWork.Repository<Voucher>().Delete(voucher);

            var deleted = await _unitOfWork.SaveChangesAsync(cancellationToken) > 0;

            if (deleted)
            {
                _logger.LogInfo($"VoucherService: Voucher with ID {modelId} deleted successfully.");
            }
            else
            {
                _logger.LogWarn($"VoucherService: Voucher with ID {modelId} was not deleted because no changes were saved.");
            }

            return deletedVoucher;
        }

        private async Task<string> GenerateVoucherNumberAsync(
            string voucherType,
            CancellationToken cancellationToken = default)
        {
            if (string.IsNullOrWhiteSpace(voucherType))
            {
                _logger.LogWarn("VoucherService: Voucher type is required to generate a voucher number.");
                throw new ArgumentException(
                    "نوع السند مطلوب.",
                    nameof(voucherType));
            }

            string typeCode;

            if (voucherType.Trim() == VoucherType.Receipt)
            {
                typeCode = "REC";
            }
            else if (voucherType.Trim() == VoucherType.Payment)
            {
                typeCode = "PAY";
            }
            else
            {
                _logger.LogWarn($"VoucherService: Invalid voucher type '{voucherType}' supplied for voucher number generation.");
                throw new ArgumentException(
                    "نوع السند غير صالح.",
                    nameof(voucherType));
            }
            var year = DateTime.Now.Year;
            var prefix = $"{typeCode}-{year}-";

            var lastVoucherNumber = await _unitOfWork.Repository<Voucher>()
                .NoTrackingSelect(DeletedStatus.All)
                .Where(v => v.VoucherNumber.StartsWith(prefix))
                .OrderByDescending(v => v.VoucherNumber)
                .Select(v => v.VoucherNumber)
                .FirstOrDefaultAsync(cancellationToken);

            var lastSequence = 0;

            if (!string.IsNullOrEmpty(lastVoucherNumber))
            {
                var sequencePart = lastVoucherNumber.Substring(prefix.Length);

                if (!int.TryParse(
                        sequencePart,
                        NumberStyles.None,
                        CultureInfo.InvariantCulture,
                        out lastSequence))
                {
                    _logger.LogWarn($"VoucherService: Invalid existing voucher number '{lastVoucherNumber}' encountered while generating a new number.");
                    throw new InvalidOperationException(
                        $"رقم السند غير صالح: {lastVoucherNumber}");
                }
            }

            var nextSequence = lastSequence + 1;

            _logger.LogDebug(
                $"VoucherService: Generated voucher number for type '{voucherType}' with sequence {nextSequence}.");

            return $"{prefix}{nextSequence:D6}";
        }
    }
}
