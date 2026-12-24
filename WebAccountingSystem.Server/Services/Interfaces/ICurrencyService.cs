using AccountingSystem.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

using WebAccountingSystem.Server.DTOs;
using WebAccountingSystem.Server.DTOs.CurrencyDTOs;

namespace AccountingSystem.Services.Interfaces
{
    public interface ICurrencyService
    {
        Task<List<CurrencyDto>> GetAllCurrenciesAsync(CancellationToken cancellationToken = default);
        Task<PagedResultDto<CurrencyDto, CurrencyFilterDto>> GetPagedCurrenciesAsync(CurrencyFilterDto filter);
        Task<CurrencyDto> GetCurrencyByIdAsync(Guid id, CancellationToken cancellationToken = default);
        Task<CurrencyDto> GetCurrencyWithValidExchangeRateAsync(Guid id, decimal exchangeRate, CancellationToken cancellationToken = default, Guid? originalCurrencyGuid = null);
        Task<CurrencyDto> CreateCurrencyAsync(CreateCurrencyDto model);
        Task<CurrencyDto> UpdateCurrencyAsync(Guid id, UpdateCurrencyDto model);
        Task<CurrencyDto> DeleteCurrencyAsync(Guid modelId, CancellationToken cancellationToken = default);
        Task EnsureExactlyOneMainCurrencyAsync(string operation, CancellationToken cancellationToken = default);

    }
}
