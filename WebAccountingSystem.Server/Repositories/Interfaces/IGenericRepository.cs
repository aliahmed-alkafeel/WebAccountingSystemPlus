using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using AccountingSystem.Entities;

namespace Data.Repositories.Interfaces
{
    public interface IGenericRepository<T> where T : IBaseEntity
    {
        IQueryable<T> Select(DeletedStatus status = DeletedStatus.NotDeleted);
        IQueryable<T> NoTrackingSelect(DeletedStatus status = DeletedStatus.NotDeleted);
        Task<T?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default, DeletedStatus status = DeletedStatus.NotDeleted);
        Task AddAsync(T obj, CancellationToken cancellationToken = default);
        Task AddRangeAsync(IEnumerable<T> objects);
        void Update(T obj);
        void UpdateRange(IEnumerable<T> objects);
        void Delete(T obj);
        void DeleteRange(IEnumerable<T> objects);
    }
    public enum DeletedStatus
    {
        All,
        Deleted,
        NotDeleted
    }
}
