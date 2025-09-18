using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Talabat.core.Entities
{
    public class ProductBrand : BaseEntity
    {
      
        public string Name { get; set; }
        //لو حطيت كوليكشن من النافيجاشن هنا يبقى البيزنس محتاج انك تروح تجيب كل المنتجات اللي في براند 
        //public List<Product> Products { get; set; }
    }
}
