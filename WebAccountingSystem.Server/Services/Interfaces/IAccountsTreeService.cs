using AccountingSystem.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using WebAccountingSystem.Server.DTOs;
using WebAccountingSystem.Server.DTOs.AccountsTreeDTOs;

namespace AccountingSystem.Services.Interfaces
{
    public interface IAccountsTreeService
    {
        Task<List<AccountsTreeDto>> GetAllAccountsAsync(CancellationToken cancellationToken = default);
        Task<List<AccountsTreeDto>> GetValidParentAccountsAsync(bool isChildActive, CancellationToken cancellationToken = default);
        Task<PagedResultDto<AccountsTreeDto, AccountsTreeFilterDto>> GetPagedAccountsAsync(AccountsTreeFilterDto filter);
        Task<AccountsTreeDto> GetAccountByIdAsync(Guid id, CancellationToken cancellationToken = default);
        Task<AccountsTreeDto> CreateAccountAsync(CreateAccountsTreeDto model);
        Task<AccountsTreeDto> UpdateAccountAsync(Guid id, UpdateAccountsTreeDto model);
        Task<AccountsTreeDto> DeleteAccountAsync(Guid modelId, CancellationToken cancellationToken = default);
    }
}
