using AccountingSystem.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using WebAccountingSystem.Server.DTOs;
using WebAccountingSystem.Server.DTOs.BillDTOs;

namespace AccountingSystem.Services.Interfaces
{
    public interface IBillService
    {
        Task<List<BillDto>> GetAllBillsAsync(CancellationToken cancellationToken = default);
        Task<PagedResultDto<BillDto, BillFilterDto>> GetPagedBillsAsync(BillFilterDto filter);
        Task<BillDto> GetBillByIdAsync(Guid id, CancellationToken cancellationToken = default);
        Task<BillDto?> GetBillByNumberAsync(int billNumber, CancellationToken cancellationToken = default);
        Task<int> GetNextBillNumberAsync(CancellationToken cancellationToken = default);
        Task<BillDto?> BrowseBillsAsync(Guid? currentId, bool next, CancellationToken cancellationToken = default);
        Task<BillDto> CreateBillAsync(CreateBillDto model);
        Task<BillDto> UpdateBillAsync(Guid id, UpdateBillDto model);
        Task<BillDto> DeleteBillAsync(Guid modelId, CancellationToken cancellationToken = default);
    }
}
