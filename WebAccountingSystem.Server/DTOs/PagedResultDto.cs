namespace WebAccountingSystem.Server.DTOs
{
    public class PagedResultDto<T, TFilter> where TFilter : PagedFilterDto
    {
        public required PaginatedListDto<T> Items { get; init; }
        public required TFilter Filter { get; init; }
    }
}
