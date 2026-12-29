using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using Data.Repositories.Interfaces;
using AccountingSystem.Entities;
using AccountingSystem.Data;
using AccountingSystem.Repositories.Interfaces;
using Data.Repositories.Implementations;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;
using System.Data;

namespace AccountingSystem.Repositories.Implementations
{
    public class UnitOfWork : IUnitOfWork
    {
        private readonly AccountantDbContext _context;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly Dictionary<Type, object> _repositories = [];

        public UnitOfWork(AccountantDbContext context, IHttpContextAccessor httpContextAccessor)
        {
            _context = context;
            _httpContextAccessor = httpContextAccessor;
        }
        public IGenericRepository<T> Repository<T>() where T : class, IBaseEntity
        {
            var type = typeof(T);

            if (!_repositories.TryGetValue(type, out var repo))
            {
                repo = new GenericRepository<T>(_context, _httpContextAccessor);
                _repositories[type] = repo;
            }

            return (IGenericRepository<T>)repo;
        }

        public async Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
        {
            return await _context.SaveChangesAsync(cancellationToken);
        }

        public async ValueTask DisposeAsync()
        {
            await _context.DisposeAsync();
        }
    }
}
