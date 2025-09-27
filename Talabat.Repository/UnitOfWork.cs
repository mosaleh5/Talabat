using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Talabat.core.Entities;
using Talabat.core.Repository;
using Talabat.Repository.Data;

namespace Talabat.Repository
{
    public class UnitOfWork : IUnitOfWork
    {
        private Hashtable _repositories;
        private readonly StoreContext _dbContext;

        public UnitOfWork( StoreContext dbContext)
        {
            _repositories = new Hashtable();
            _dbContext = dbContext;
        }

        public Task<int> CompleteAsync()
        => _dbContext.SaveChangesAsync();


        public IGenericRepository<TEntity> Repository<TEntity>() where TEntity : BaseEntity
        {
            var type = typeof(TEntity).Name;
            if (!_repositories.ContainsKey(type))
            {
                var repo = new GenericRepository<TEntity>(_dbContext);
                _repositories.Add(type, repo);
            }
            return _repositories[type] as IGenericRepository<TEntity>;
        }

        ValueTask IAsyncDisposable.DisposeAsync()
        =>_dbContext.DisposeAsync(); 
    }
}
