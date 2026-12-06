using Microsoft.EntityFrameworkCore;
using WebAccountingSystem.Server.DTOs;
using System.Linq.Expressions;

namespace WebAccountingSystem.Server.Extensions
{
    public static class PaginationExtension
    {
        public static Task<PaginatedListDto<T>> ToPagedListAsync<T>(
            this IOrderedQueryable<T> query,
            int page,
            int pageSize,
            CancellationToken cancellationToken = default) =>
            CreatePageAsync(query, page, pageSize, items => items, cancellationToken);

        public static async Task<PagedResultDto<TDto, TFilter>> ToPagedResultAsync<TEntity, TDto, TFilter>(
            this IOrderedQueryable<TEntity> query,
            TFilter filter,
            Expression<Func<TEntity, TDto>> selector)
            where TFilter : PagedFilterDto
        {
            var page = await query.ToPagedListAsync(filter.Page, filter.PageSize, selector, filter.CancellationToken);
            return new PagedResultDto<TDto, TFilter> { Items = page, Filter = filter };
        }

        public static Task<PaginatedListDto<TDto>> ToPagedListAsync<TEntity, TDto>(
            this IOrderedQueryable<TEntity> query,
            int page,
            int pageSize,
            Expression<Func<TEntity, TDto>> selector,
            CancellationToken cancellationToken = default) =>
            CreatePageAsync(query, page, pageSize, items => items.Select(selector), cancellationToken);

        private static async Task<PaginatedListDto<TDto>> CreatePageAsync<TEntity, TDto>(
            IOrderedQueryable<TEntity> query,
            int page,
            int pageSize,
            Func<IQueryable<TEntity>, IQueryable<TDto>> project,
            CancellationToken cancellationToken = default)
        {
            page = Math.Max(1, page);
            pageSize = pageSize < 1 ? 10 : Math.Min(pageSize, 1000);

            var totalCount = await query.CountAsync(cancellationToken);
            var offset = (long)(page - 1) * pageSize;

            var items = offset >= totalCount
                ? new List<TDto>()
                : await project(query.Skip((int)offset).Take(pageSize)).ToListAsync(cancellationToken);

            return new PaginatedListDto<TDto>
            {
                Items = items,
                CurrentPage = page,
                PageSize = pageSize,
                TotalCount = totalCount,
                TotalPages = (int)Math.Ceiling(totalCount / (double)pageSize)
            };
        }
    }
}
