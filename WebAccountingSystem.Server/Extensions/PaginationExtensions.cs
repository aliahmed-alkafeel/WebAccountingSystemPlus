using Microsoft.EntityFrameworkCore;
using WebAccountingSystem.Server.DTOs;
using System.Linq.Expressions;

namespace WebAccountingSystem.Server.Extensions
{
    public static class PaginationExtension
    {
        public static IOrderedQueryable<TEntity> OrderByDirection<TEntity, TKey>(
            this IQueryable<TEntity> query,
            Expression<Func<TEntity, TKey>> key,
            string? sortOrder) =>
            sortOrder == "desc" ? query.OrderByDescending(key) : query.OrderBy(key);


        public static Task<PagedResultDto<TDto, TFilter>> ToPagedResultAsync<TEntity, TDto, TFilter>(
            this IOrderedQueryable<TEntity> query,
            TFilter filter,
            Expression<Func<TEntity, TDto>> selector)
            where TFilter : PagedFilterDto =>
            CreatePageAsync(query, filter.Page, filter.PageSize, items => items.Select(selector),
                new PagedResultDto<TDto, TFilter> { Filter = filter }, filter.CancellationToken);

        private static async Task<TPage> CreatePageAsync<TEntity, TDto, TPage>(
            IOrderedQueryable<TEntity> query,
            int page,
            int pageSize,
            Func<IQueryable<TEntity>, IQueryable<TDto>> project,
            TPage result,
            CancellationToken cancellationToken)
            where TPage : PaginatedListDto<TDto>
        {
            page = Math.Max(1, page);
            pageSize = pageSize < 1 ? 10 : Math.Min(pageSize, 1000);

            var totalCount = await query.CountAsync(cancellationToken);
            var offset = (long)(page - 1) * pageSize;

            result.Items = offset >= totalCount
                ? new List<TDto>()
                : await project(query.Skip((int)offset).Take(pageSize)).ToListAsync(cancellationToken);
            result.CurrentPage = page;
            result.PageSize = pageSize;
            result.TotalCount = totalCount;
            result.TotalPages = (int)Math.Ceiling(totalCount / (double)pageSize);
            return result;
        }
    }
}
