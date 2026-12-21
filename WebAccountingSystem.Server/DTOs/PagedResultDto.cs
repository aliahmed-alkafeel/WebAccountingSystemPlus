namespace WebAccountingSystem.Server.DTOs
{
    public class PagedResultDto<T, TFilter> : PaginatedListDto<T> where TFilter : PagedFilterDto
    {
        public required TFilter Filter { get; init; }
    }
}
