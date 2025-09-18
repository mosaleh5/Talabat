using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;
using Talabat.core.Entities;

namespace Talabat.core.Specification
{
    public interface ISpecification<T> where T :BaseEntity
    { 
        // _dbContext.Prodcuts .Include(p => p.ProductType).Include(p => p.ProductBrand).ToListAsync();

        //sign for property for where condition [Where (P =p.id == id )]
        //signture for property
        public Expression<Func<T , bool>> Criteria { get; set; }
        //sign for property for list of includ [.Include(p => p.ProductType).Include(p => p.ProductBrand)]
        public List<Expression<Func<T , object>>> Includes { get; set; }
        //prop for OrderBy
        public Expression<Func<T , object>> OrderBy { get; set; }
        //prop for OrderByDescending
        public Expression<Func<T, object>> OrderByDescending { get; set; }
        //Take(2)
        public int Take { get; set; }
        //Skip(2)
        public int Skip { get; set; }
        public bool  IsPaginationEnabled { get; set; }
    }
}
