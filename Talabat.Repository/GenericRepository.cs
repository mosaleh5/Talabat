using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Talabat.core.Entities;
using Talabat.core.Repository;
using Talabat.core.Specification;
using Talabat.Repository.Data;

namespace Talabat.Repository
{
    public class GenericRepository<T> : IGenericRepository<T> where T : BaseEntity
    {
        private readonly StoreContext _dbContext;

        public GenericRepository(StoreContext dbContext)
        {
            _dbContext = dbContext;
        }
        public async Task<IReadOnlyList<T>> GetAllAsync()
        {
          /*  if (typeof(T) == typeof(Product))
            {
                return (IReadOnlyList<T>) await _dbContext.Prodcuts // Fixed the typo in "Prodcuts"
                    .Include(p => p.ProductType)
                    .Include(p => p.ProductBrand)
                    .ToListAsync();
            }
            else
            {*/
                return await _dbContext.Set<T>().ToListAsync();
                
            //}
        }

    

        public async Task<T> GetByIdAsync(int id)
       => await _dbContext.Set<T>().FindAsync(id); // search in local first 
        //=> await _dbContext.Set<T>().Where(x=>x.Id == id).FirstOrDefaultAsync(); search in database direct
        //


        public async Task<IReadOnlyList<T>> GetAllWithSpecAsync(ISpecification<T> Spec)
        {
            return await ApplySpecification(Spec).ToListAsync();

        }

        public async Task<T> GetEntityWithSpecAsync(ISpecification<T> Spec)
        {
            return await ApplySpecification(Spec).FirstOrDefaultAsync();
        }

        private IQueryable<T> ApplySpecification(ISpecification<T> Spec)
        {
            return SpecificationEvalutor<T>.GetQuery(_dbContext.Set<T>(), Spec);
        }

        public async Task<int> GetCountWithSpecAsync(ISpecification<T> Spec)
        {
            return await ApplySpecification(Spec).CountAsync();
        }

        public async Task AddAsync(T item)
        => await _dbContext.Set<T>().AddAsync(item);
        

        public void Update(T item)
             => _dbContext.Update(item);

        public void Delete(T item)
            => _dbContext.Remove(item);
    }
}
