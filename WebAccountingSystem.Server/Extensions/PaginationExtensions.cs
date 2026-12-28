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


        public static async Task<PaginatedListDto<T>> ToPagedListAsync<T>(
            this IQueryable<T> query,
            int page,
            int pageSize,
            CancellationToken cancellationToken = default)
        {
            page = Math.Max(1, page);
            pageSize = pageSize < 1 ? 10 : Math.Min(pageSize, 1000);

            var totalCount = await query.CountAsync(cancellationToken);

            return new PaginatedListDto<T>
            {
                Items = await query
                    .Skip((page - 1) * pageSize)
                    .Take(pageSize)
                    .ToListAsync(cancellationToken),

                CurrentPage = page,
                PageSize = pageSize,
                TotalCount = totalCount,
                TotalPages = (int)Math.Ceiling(totalCount / (double)pageSize)
            };
        }

        public static async Task<PagedResultDto<TDto, TFilter>> ToPagedResultAsync<TEntity, TDto, TFilter>(
            this IOrderedQueryable<TEntity> query,
            TFilter filter,
            Expression<Func<TEntity, TDto>> selector)
            where TFilter : PagedFilterDto
        {
            var result = await query.Select(selector)
                .ToPagedListAsync(filter.Page, filter.PageSize, filter.CancellationToken);

            return new PagedResultDto<TDto, TFilter>
            {
                Items = result.Items,
                CurrentPage = result.CurrentPage,
                PageSize = result.PageSize,
                TotalCount = result.TotalCount,
                TotalPages = result.TotalPages,
                Filter = filter
            };
        }
    }
}
