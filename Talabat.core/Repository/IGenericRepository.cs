using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Talabat.core.Entities;
using Talabat.core.Specification;

namespace Talabat.core.Repository
{
    public interface IGenericRepository<T> where T : BaseEntity
    {
        #region withOut specifications
        Task< IReadOnlyList<T>> GetAllAsync();
        Task<T> GetByIdAsync(int id);
        #endregion

        Task<IReadOnlyList<T>> GetAllWithSpecAsync(ISpecification<T> Spec);
        Task<T> GetEntityWithSpecAsync(ISpecification<T> Spec);

        Task<int> GetCountWithSpecAsync(ISpecification<T> Spec);
        Task AddAsync(T item);
        void Update(T item);
        void Delete(T item);


    }
}
