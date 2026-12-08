using AccountingSystem.Data;
using AccountingSystem.Entities;
using Data.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;
using AccountingSystem.Extensions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace Data.Repositories.Implementations
{
    public class GenericRepository<T> : IGenericRepository<T> where T : class,IBaseEntity
    {
        private readonly DbSet<T> _dbSet;
        private Guid? userId;
        public GenericRepository(AccountantDbContext context, IHttpContextAccessor httpContextAccessor)
        {
            _dbSet = context.Set<T>();
            userId = httpContextAccessor.HttpContext?.User.GetUserId();
        }


        public IQueryable<T> Select(DeletedStatus status = DeletedStatus.NotDeleted)
        {
            if (status == DeletedStatus.All)
            {
                return _dbSet.AsQueryable();
            }
            var isDeleted = status == DeletedStatus.Deleted;
            return _dbSet.AsQueryable().Where(m => m.IsDeleted == isDeleted);
        }
        public IQueryable<T> NoTrackingSelect(DeletedStatus status = DeletedStatus.NotDeleted)
        {
            if (status == DeletedStatus.All)
            {
                return _dbSet.AsNoTracking().AsQueryable();
            }
            var isDeleted = status == DeletedStatus.Deleted;
            return _dbSet.AsNoTracking().AsQueryable().Where(m => m.IsDeleted == isDeleted);
        }


        public async Task<T?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default, DeletedStatus status = DeletedStatus.NotDeleted)
        {
            if (status == DeletedStatus.All)
            {
                return await _dbSet.FirstOrDefaultAsync(x => x.Id == id, cancellationToken);
            }
            var isDeleted = status == DeletedStatus.Deleted;
            return await _dbSet.FirstOrDefaultAsync(x => x.Id == id && x.IsDeleted == isDeleted, cancellationToken);
        }

        public async Task AddAsync(T obj, CancellationToken cancellationToken = default)
        {
            //obj.CreatedById = userId!.Value;
            obj.CreatedAt = DateTime.Now;
            await _dbSet.AddAsync(obj, cancellationToken);
        }
        public async Task AddRangeAsync(IEnumerable<T> objects)
        {
            var createdAt = DateTime.Now;

            foreach (var obj in objects)
            {
                obj.CreatedById = userId!.Value;
                obj.CreatedAt = createdAt;
            }
            await _dbSet.AddRangeAsync(objects);
        }
        public void Update(T obj)
        {
            obj.ModifiedDate = DateTime.Now;
            obj.ModifiedById = userId;
            _dbSet.Update(obj);
        }

        public void UpdateRange(IEnumerable<T> objects)
        {
            foreach (var obj in objects)
            {
                obj.ModifiedById = userId;
                obj.ModifiedDate = DateTime.Now;
            }
            _dbSet.UpdateRange(objects);
        }
        public void Delete(T obj)
        {
            obj.IsDeleted = true;
            obj.DeletedAt = DateTime.Now;
            obj.DeletedById = userId;
            _dbSet.Update(obj);
        }
        public void DeleteRange(IEnumerable<T> objects)
        {
            var deletedAt = DateTime.Now;

            foreach (var obj in objects)
            {
                obj.IsDeleted = true;
                obj.DeletedAt = deletedAt;
                obj.DeletedById = userId;
            }

            _dbSet.UpdateRange(objects);
        }

    }
}
