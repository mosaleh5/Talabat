using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Query;
using System;
using System.Buffers.Text;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Talabat.core.Entities;
using Talabat.core.Specification;

namespace Talabat.Repository
{
   public   class SpecificationEvalutor<T> where T : BaseEntity
    {
        //fun to build query 
        //=> await _dbContext.Set<T>().Where(x=>x.Id == id).Include(p => p.ProductType).Include(p => p.ProductBrand) .ToListAsync();
        public static IQueryable<T> GetQuery(IQueryable<T> inputQuery , ISpecification<T> Spec)
        {
            var Query = inputQuery;//_dbContext.Set<T>()
            if (Spec.Criteria is not null)
            {
                Query = Query.Where(Spec.Criteria);//_dbContext.Set<T>().Where(x=>x.Id == id)
            }
            if (Spec.OrderBy is not null)
            {
                Query = Query.OrderBy(Spec.OrderBy);
            }
            if (Spec.OrderByDescending is not null)
            {
                Query = Query.OrderByDescending(Spec.OrderByDescending);
            }
            if (Spec.IsPaginationEnabled)
            {
                Query = Query.Skip(Spec.Skip).Take(Spec.Take);
            } 
            //Include(p => p.ProductType).Include(p => p.ProductBrand)
            Query = Spec.Includes.Aggregate(Query ,(CurrentQuery , IncludeExpression) => CurrentQuery.Include(IncludeExpression));

            return Query; 
        }
    }
}
