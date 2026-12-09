using AccountingSystem.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

using WebAccountingSystem.Server.DTOs;
using WebAccountingSystem.Server.DTOs.VouchersDTOs;

namespace AccountingSystem.Services.Interfaces
{
    public interface IVoucherService
    {
        Task<List<VoucherDto>> GetAllVouchersAsync(CancellationToken cancellationToken = default);
        Task<PagedResultDto<VoucherDto, VoucherFilterDto>> GetPagedVouchersAsync(VoucherFilterDto filter);
        Task<VoucherDto> GetVoucherByIdAsync(Guid id, CancellationToken cancellationToken = default);
        Task<VoucherDto> CreateVoucherAsync(CreateVoucherDto model);
        Task<VoucherDto> UpdateVoucherAsync(Guid id, UpdateVoucherDto model);
        Task<VoucherDto> DeleteVoucherAsync(Guid modelId, CancellationToken cancellationToken = default);
    }
}
