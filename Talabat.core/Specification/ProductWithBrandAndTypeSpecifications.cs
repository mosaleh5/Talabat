using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Talabat.core.Entities;

namespace Talabat.core.Specification
{
    public class ProductWithBrandAndTypeSpecifications:BaseSpecification<Product>
    {
        //CTOR is used for get all Products 
        public ProductWithBrandAndTypeSpecifications(ProductSpecParams Params)
            :base(p=>
            (string.IsNullOrEmpty(Params.Search) || p.Name.ToLower().Contains(Params.Search))
            &&
            (!Params.BrandId.HasValue || p.ProductBrandId == Params.BrandId)
            && 
            (!Params.TypeId.HasValue || p.ProductTypeId == Params.TypeId)
            )
        {
           Includes.Add(P=>P.ProductType); 
            Includes.Add(P=>P.ProductBrand);
            
            if (string.IsNullOrEmpty(Params.Sort))
            {
                switch (Params.Sort)
                {
                    case "PriceAsc":
                        AddOrderBy(P => P.Price);
                        break;
                    case "PriceDesc":
                        AddOrderByDescending(P => P.Price);
                        break;
                    default:
                        AddOrderBy(P => P.Name);
                        break;
                }
            }
            //product 100 
            //pagesize 10
            //pageindex 5
            //skip 40
            //take 10

            ApplyPagination(Params.PageSize * (Params.PageIndex - 1), Params.PageSize);
        }
        public ProductWithBrandAndTypeSpecifications(int id) : base(P=>P.Id == id)
        {
            Includes.Add(P => P.ProductType);
            Includes.Add(P => P.ProductBrand);
        }
    }
}
