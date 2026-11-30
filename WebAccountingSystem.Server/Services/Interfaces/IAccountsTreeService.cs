using AccountingSystem.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
namespace AccountingSystem.Services.Interfaces
{
    public interface IAccountsTreeService
    {
        Task<List<AccountsTreeDto>> GetAllAccountsAsync(CancellationToken cancellationToken = default);
        Task<AccountsTreeDto> GetAccountByIdAsync(Guid id, CancellationToken cancellationToken = default);
        Task<AccountsTreeDto> CreateAccountAsync(CreateAccountsTreeDto model);
        Task<AccountsTreeDto> UpdateAccountAsync(UpdateAccountsTreeDto model);
        Task<AccountsTreeDto> DeleteAccountAsync(Guid modelId, CancellationToken cancellationToken = default);
    }
}
