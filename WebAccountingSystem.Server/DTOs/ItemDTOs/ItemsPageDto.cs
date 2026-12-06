using AccountingSystem.DTOs;
using AccountingSystem.Entities;

namespace WebAccountingSystem.Server.DTOs.ItemDTOs
{
    public class ItemsPageDto : BaseDto
    {
        public PaginatedListDto<ItemDto> Items { get; set; } = new();
        public ItemFilterDto Filter { get; set; } = new();
    }
}
