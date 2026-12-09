using AccountingSystem.DTOs;
using AccountingSystem.Entities;

namespace WebAccountingSystem.Server.DTOs.ItemDTOs
{
    public class ItemsPageDto : BaseDto
    {
        public Guid Id { get; set; }

        public string Notes { get; set; } = string.Empty;

        public PaginatedListDto<ItemDto> Items { get; set; } = new();
        public ItemFilterDto Filter { get; set; } = new();
    }
}
