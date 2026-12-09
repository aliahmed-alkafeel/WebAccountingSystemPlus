using AccountingSystem.DTOs;

namespace WebAccountingSystem.Server.DTOs
{
    public class PaginatedListDto<T> : BaseDto
    {
        public Guid Id { get; set; }

        public List<T> Items { get; set; } = [];
        public int CurrentPage { get; set; }
        public int TotalPages { get; set; }
        public int PageSize { get; set; }
        public int TotalCount { get; set; }

        public bool HasPreviousPage => CurrentPage > 1;
        public bool HasNextPage => CurrentPage < TotalPages;
    }
}
