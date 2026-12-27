
using AccountingSystem.Services.Interfaces;
using AccountingSystem.Repositories.Interfaces;
using AccountingSystem.DTOs;
using AccountingSystem.Entities;
using AccountingSystem.Exceptions.BadRequest;
using AccountingSystem.Exceptions.NotFound;
using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

using WebAccountingSystem.Server.DTOs;
using WebAccountingSystem.Server.DTOs.CurrencyDTOs;
using WebAccountingSystem.Server.Exceptions;
using WebAccountingSystem.Server.Extensions;

namespace AccountingSystem.Services.Implementations
{
    public class CurrencyService : ICurrencyService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly ILoggerManager _logger;

        public CurrencyService(IUnitOfWork unitOfWork, ILoggerManager logger)
        {
            _unitOfWork = unitOfWork;
            _logger = logger;
        }

        public Task<PagedResultDto<CurrencyDto, CurrencyFilterDto>> GetPagedCurrenciesAsync(CurrencyFilterDto filter)
        {
            var query = _unitOfWork.Repository<Currency>().NoTrackingSelect();

            if (filter.Search?.Trim() is { Length: > 0 } search)
                query = query.Where(currency => currency.CurrencyName.Contains(search) || currency.CurrencySymbol.Contains(search));
            if (filter.IsActive is bool isActive)
                query = query.Where(currency => currency.IsActive == isActive);
            if (filter.IsMain is bool isMain)
                query = query.Where(currency => currency.IsMain == isMain);

            var ordered = filter.SortBy switch
            {
                "currencyName" => query.OrderByDirection(currency => currency.CurrencyName, filter.SortOrder),
                "currencySymbol" => query.OrderByDirection(currency => currency.CurrencySymbol, filter.SortOrder),
                "currencyEqual" => query.OrderByDirection(currency => currency.CurrencyEqual, filter.SortOrder),
                "isMain" => query.OrderByDirection(currency => currency.IsMain, filter.SortOrder),
                "isActive" => query.OrderByDirection(currency => currency.IsActive, filter.SortOrder),
                "notes" => query.OrderByDirection(currency => currency.Notes, filter.SortOrder),
                _ => query.OrderBy(currency => currency.CurrencyName)
            };

            return ordered.ToPagedResultAsync(filter, currency => new CurrencyDto
            {
                Id = currency.Id,
                CreatedUserId = currency.CreatedById ?? Guid.Empty,
                CurrencyName = currency.CurrencyName,
                CurrencySymbol = currency.CurrencySymbol,
                CurrencyEqual = currency.CurrencyEqual,
                IsMain = currency.IsMain,
                IsActive = currency.IsActive,
                Notes = currency.Notes
            });
        }

        public async Task<List<CurrencyDto>> GetAllCurrenciesAsync(CancellationToken cancellationToken = default)
        {
            _logger.LogDebug("CurrencyService: GetAllCurrenciesAsync started.");

            var currencies = await _unitOfWork.Repository<Currency>()
                .NoTrackingSelect()
                .Select(c => new CurrencyDto
                {
                    Id = c.Id,
                    CreatedUserId = c.CreatedById ?? Guid.Empty,
                    CurrencyName = c.CurrencyName,
                    CurrencySymbol = c.CurrencySymbol,
                    CurrencyEqual = c.CurrencyEqual,
                    IsMain = c.IsMain,
                    IsActive = c.IsActive,
                    Notes = c.Notes
                })
                .ToListAsync(cancellationToken);

            _logger.LogInfo($"CurrencyService: Retrieved {currencies.Count} currencies successfully.");
            return currencies;
        }

        public async Task<CurrencyDto> GetCurrencyByIdAsync(Guid id, CancellationToken cancellationToken = default)
        {
            _logger.LogDebug($"CurrencyService: GetCurrencyByIdAsync started for currency ID {id}.");

            var currency = await _unitOfWork.Repository<Currency>()
                .NoTrackingSelect()
                .Where(c => c.Id == id)
                .Select(c => new CurrencyDto
                {
                    Id = c.Id,
                    CreatedUserId = c.CreatedById ?? Guid.Empty,
                    CurrencyName = c.CurrencyName,
                    CurrencySymbol = c.CurrencySymbol,
                    CurrencyEqual = c.CurrencyEqual,
                    IsMain = c.IsMain,
                    IsActive = c.IsActive,
                    Notes = c.Notes
                })
                .FirstOrDefaultAsync(cancellationToken);

            if (currency == null)
            {
                _logger.LogWarn($"CurrencyService: Currency with ID {id} was not found.");
                throw new CurrencyNotFoundException(id);
            }

            _logger.LogInfo($"CurrencyService: Currency with ID {id} retrieved successfully.");
            return currency;
        }

        public async Task<CurrencyDto> GetCurrencyWithValidExchangeRateAsync(
            Guid id, decimal exchangeRate, CancellationToken cancellationToken = default, Guid? originalCurrencyGuid = null)
        {
            var currency = await GetCurrencyByIdAsync(id, cancellationToken);

            if (!currency.IsActive && id != originalCurrencyGuid)
                throw new ConflictException("يجب اختيار عملة فعّالة.");

            if (currency.IsMain && exchangeRate != 1m)
                throw new BadRequestException("يجب أن يساوي سعر الصرف للعملة الرئيسية 1.");

            return currency;
        }

        public async Task<CurrencyDto> CreateCurrencyAsync(CreateCurrencyDto model)
        {
            if (model == null)
            {
                _logger.LogWarn("CurrencyService: CreateCurrencyAsync received a null model.");
                throw new ArgumentNullException(nameof(model), "بيانات العملة مطلوبة.");
            }

            _logger.LogDebug(
                $"CurrencyService: CreateCurrencyAsync started for currency '{model.CurrencyName}' " +
                $"(symbol: '{model.CurrencySymbol}', isMain: {model.IsMain}).");

            // حماية العملة الرئيسية الحالية عند تعيين عملة جديدة كرئيسية.
            if (model.IsMain &&
                await DemoteCurrentMainCurrencyAsync(
                    null, "تعيين عملة جديدة كعملة رئيسية", model.CancellationToken))
            {
                // حفظ إلغاء الرئاسة أولاً لتجنب تعارض الفهرس الفريد.
                await _unitOfWork.SaveChangesAsync(model.CancellationToken);
            }

            var currency = new Currency
            {
                CurrencyName = model.CurrencyName,
                CurrencySymbol = model.CurrencySymbol,
                CurrencyEqual = model.IsMain ? 1m : model.CurrencyEqual,
                IsMain = model.IsMain,
                IsActive = model.IsMain ? true : model.IsActive,
                Notes = model.Notes
            };

            await _unitOfWork.Repository<Currency>().AddAsync(currency, model.CancellationToken);

            var created = await _unitOfWork.SaveChangesAsync(model.CancellationToken) > 0;

            if (created)
            {
                _logger.LogInfo($"CurrencyService: Currency with ID {currency.Id} created successfully.");
            }
            else
            {
                _logger.LogWarn($"CurrencyService: Currency '{model.CurrencyName}' was not created because no changes were saved.");
            }

            return await GetCurrencyByIdAsync(currency.Id, model.CancellationToken);
        }

        public async Task<CurrencyDto> UpdateCurrencyAsync(Guid id, UpdateCurrencyDto model)
        {
            if (model == null)
            {
                _logger.LogWarn("CurrencyService: UpdateCurrencyAsync received a null model.");
                throw new ArgumentNullException(nameof(model), "بيانات العملة مطلوبة.");
            }

            _logger.LogDebug($"CurrencyService: UpdateCurrencyAsync started for currency ID {id}.");

            var currency = await _unitOfWork.Repository<Currency>()
                .Select()
                .FirstOrDefaultAsync(c => c.Id == id, model.CancellationToken);

            if (currency == null)
            {
                _logger.LogWarn($"CurrencyService: Currency with ID {id} was not found for update.");
                throw new CurrencyNotFoundException(id);
            }

            var currencyEqual = model.IsMain ? 1m : model.CurrencyEqual;

            // حماية العملة الرئيسية:
            if (currency.IsMain)
            {
                // نتحقق فقط من التغييرات الحساسة، وليس البيانات التعريفية.
                var hasChangedProtectedData =
                    currency.CurrencyEqual != currencyEqual ||
                    currency.IsMain != model.IsMain ||
                    currency.IsActive != model.IsActive;

                if (hasChangedProtectedData &&
                    await HasTransactionsAsync(currency.Id, model.CancellationToken))
                {
                    _logger.LogWarn(
                        $"CurrencyService: Currency with ID {currency.Id} cannot be updated because it is the main currency " +
                        "and is linked to existing transactions.");
                    throw new InvalidOperationException(
                        "لا يمكن تغيير معامل التحويل أو حالة التفعيل أو صفة العملة الرئيسية " +
                        "لأن العملة مرتبطة بمعاملات سابقة (فواتير أو سندات).");
                }
            }
            else if (model.IsMain)
            {
                // تعيين عملة أخرى كرئيسية.
                // يجب التأكد من إمكانية إلغاء رئاسة العملة الرئيسية الحالية.
                if (await DemoteCurrentMainCurrencyAsync(
                        id, "تعيين عملة أخرى كعملة رئيسية", model.CancellationToken))
                {
                    // حفظ إلغاء الرئاسة أولاً لتجنب تعارض الفهرس الفريد.
                    await _unitOfWork.SaveChangesAsync(model.CancellationToken);
                }
            }

            // تحديث بيانات العملة.
            // تغيير الاسم والرمز والملاحظات مسموح حتى للعملة الرئيسية المرتبطة بمعاملات.
            currency.CurrencyName = model.CurrencyName;
            currency.CurrencySymbol = model.CurrencySymbol;
            currency.CurrencyEqual = currencyEqual;
            currency.IsMain = model.IsMain;
            currency.IsActive = model.IsActive;
            currency.Notes = model.Notes;

            _unitOfWork.Repository<Currency>().Update(currency);

            await _unitOfWork.SaveChangesAsync(model.CancellationToken);

            _logger.LogInfo($"CurrencyService: Currency with ID {currency.Id} updated successfully.");
            return await GetCurrencyByIdAsync(currency.Id, model.CancellationToken);
        }

        /// <summary>
        /// يلغي صفة العملة الرئيسية الحالية إذا لم تكن مرتبطة بمعاملات سابقة.
        /// </summary>
        private async Task<bool> DemoteCurrentMainCurrencyAsync(
            Guid? excludedCurrencyId,
            string operation,
            CancellationToken cancellationToken = default)
        {
            var query = _unitOfWork.Repository<Currency>().Select().Where(c => c.IsMain);

            if (excludedCurrencyId.HasValue)
                query = query.Where(c => c.Id != excludedCurrencyId.Value);

            var currentMain = await query.FirstOrDefaultAsync(cancellationToken);

            if (currentMain == null)
            {
                _logger.LogDebug($"CurrencyService: No current main currency found while attempting to {operation}.");
                return false;
            }

            if (await HasTransactionsAsync(currentMain.Id, cancellationToken))
            {
                _logger.LogWarn(
                    $"CurrencyService: Cannot {operation} because current main currency with ID {currentMain.Id} " +
                    "is linked to existing transactions.");
                throw new InvalidOperationException(
                    $"لا يمكن {operation} لأن العملة الرئيسية الحالية مرتبطة " +
                    "بمعاملات سابقة (فواتير أو سندات).");
            }

            currentMain.IsMain = false;

            _unitOfWork.Repository<Currency>().Update(currentMain);

            _logger.LogDebug($"CurrencyService: Demoted currency with ID {currentMain.Id} from main currency status.");
            return true;
        }

        /// <summary>
        /// يتحقق مما إذا كانت العملة مستخدمة في فواتير أو سندات.
        /// </summary>
        private async Task<bool> HasTransactionsAsync(
            Guid currencyId,
            CancellationToken cancellationToken = default)
        {
            var isUsedInBills = await _unitOfWork.Repository<Bill>()
                .NoTrackingSelect()
                .AnyAsync(b => b.CurrencyGuid == currencyId, cancellationToken);

            if (isUsedInBills)
                return true;

            return await _unitOfWork.Repository<Voucher>()
                .NoTrackingSelect()
                .AnyAsync(v => v.CurrencyGuid == currencyId, cancellationToken);
        }

        public async Task<CurrencyDto> DeleteCurrencyAsync(Guid modelId, CancellationToken cancellationToken = default)
        {
            _logger.LogDebug($"CurrencyService: DeleteCurrencyAsync started for currency ID {modelId}.");

            var currency = await _unitOfWork.Repository<Currency>()
                .Select()
                .FirstOrDefaultAsync(c => c.Id == modelId, cancellationToken);

            if (currency == null)
            {
                _logger.LogWarn($"CurrencyService: Currency with ID {modelId} was not found for deletion.");
                throw new CurrencyNotFoundException(modelId);
            }

            // منع حذف العملة الرئيسية.
            if (currency.IsMain)
            {
                _logger.LogWarn($"CurrencyService: Currency with ID {modelId} cannot be deleted because it is the main currency.");
                throw new InvalidOperationException("لا يمكن حذف العملة الرئيسية.");
            }

            // منع حذف العملة المرتبطة بمعاملات سابقة.
            if (await HasTransactionsAsync(modelId, cancellationToken))
            {
                _logger.LogWarn($"CurrencyService: Currency with ID {modelId} cannot be deleted because it is linked to existing transactions.");
                throw new InvalidOperationException("لا يمكن حذف العملة لارتباطها بمعاملات سابقة (فواتير أو سندات).");
            }

            var deletedCurrency = await GetCurrencyByIdAsync(modelId, cancellationToken);

            _unitOfWork.Repository<Currency>().Delete(currency);

            var deleted = await _unitOfWork.SaveChangesAsync(cancellationToken) > 0;

            if (deleted)
            {
                _logger.LogInfo($"CurrencyService: Currency with ID {modelId} deleted successfully.");
            }
            else
            {
                _logger.LogWarn($"CurrencyService: Currency with ID {modelId} was not deleted because no changes were saved.");
            }

            return deletedCurrency;
        }

        public async Task EnsureExactlyOneMainCurrencyAsync(string operation, CancellationToken cancellationToken = default)
        {
            _logger.LogDebug($"CurrencyService: EnsureExactlyOneMainCurrencyAsync started for operation '{operation}'.");

            var mainCurrencyCount = await _unitOfWork.Repository<Currency>()
                .NoTrackingSelect()
                .CountAsync(c => c.IsMain, cancellationToken);

            if (mainCurrencyCount != 1)
            {
                _logger.LogWarn(
                    $"CurrencyService: Cannot {operation} because the system has {mainCurrencyCount} main currencies; " +
                    "exactly one main currency is required.");
                throw new InvalidOperationException(
                    $"لا يمكن {operation}، يجب أن توجد عملة رئيسية واحدة بالضبط في النظام.\n" +
                    "يرجى تحديد العملة الرئيسية من شاشة العملات.");
            }

            _logger.LogDebug($"CurrencyService: Main currency validation succeeded for operation '{operation}'.");
        }
    }
}
