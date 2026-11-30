using AccountingSystem.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace AccountingSystem.Services.Interfaces
{
    public interface ICurrencyService
    {
        Task<List<CurrencyDto>> GetAllCurrenciesAsync(CancellationToken cancellationToken = default);
        Task<CurrencyDto> GetCurrencyByIdAsync(Guid id, CancellationToken cancellationToken = default);
        Task<CurrencyDto> CreateCurrencyAsync(CreateCurrencyDto model);
        Task<CurrencyDto> UpdateCurrencyAsync(UpdateCurrencyDto model);
        Task<CurrencyDto> DeleteCurrencyAsync(Guid modelId, CancellationToken cancellationToken = default);
        Task EnsureExactlyOneMainCurrencyAsync(string operation, CancellationToken cancellationToken = default);

    }
}
