using AccountingSystem.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using WebAccountingSystem.Server.DTOs;
using WebAccountingSystem.Server.DTOs.ItemDTOs;

namespace AccountingSystem.Services.Interfaces
{
    public interface IItemService
    {
        Task<List<ItemDto>> GetAllItemsAsync(CancellationToken cancellationToken = default);
        Task<PagedResultDto<ItemDto, ItemFilterDto>> GetPagedItemsAsync(ItemFilterDto filter);
        Task<ItemDto> GetItemByIdAsync(Guid id, CancellationToken cancellationToken = default);
        Task<ItemDto> CreateItemAsync(CreateItemDto model);
        Task<ItemDto> UpdateItemAsync(Guid id, UpdateItemDto model);
        Task<ItemDto> DeleteItemAsync(Guid modelId, CancellationToken cancellationToken = default);
    }
}
