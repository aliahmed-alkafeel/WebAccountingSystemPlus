using AccountingSystem.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace AccountingSystem.Services.Interfaces
{
    public interface IVoucherService
    {
        Task<List<VoucherDto>> GetAllVouchersAsync(CancellationToken cancellationToken = default);
        Task<VoucherDto> GetVoucherByIdAsync(Guid id, CancellationToken cancellationToken = default);
        Task<VoucherDto> CreateVoucherAsync(CreateVoucherDto model);
        Task<VoucherDto> UpdateVoucherAsync(UpdateVoucherDto model);
        Task<VoucherDto> DeleteVoucherAsync(Guid modelId, CancellationToken cancellationToken = default);
    }
}
