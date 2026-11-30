using AccountingSystem.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
namespace AccountingSystem.Services.Interfaces
{
    public interface IBillService
    {
        Task<List<BillDto>> GetAllBillsAsync(CancellationToken cancellationToken = default);
        Task<BillDto> GetBillByIdAsync(Guid id, CancellationToken cancellationToken = default);
        Task<BillDto> GetBillByNumberAsync(int billNumber, CancellationToken cancellationToken = default);
        Task<BillDto> CreateBillAsync(CreateBillDto model);
        Task<BillDto> UpdateBillAsync(UpdateBillDto model);
        Task<BillDto> DeleteBillAsync(Guid modelId, CancellationToken cancellationToken = default);
    }
}
