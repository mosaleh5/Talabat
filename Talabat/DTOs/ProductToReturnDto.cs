using Talabat.core.Entities;

namespace Talabat.DTOs
{
    public class ProductToReturnDto
    {
        public int id { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public string PictureUrl { get; set; }
        public decimal Price { get; set; }
        public string ProductBrand { get; set; }//navigation property
        public int ProductBrandId { get; set; }
        public string ProductType { get; set; }//navigation property
        public int ProductTypeId { get; set; }
    }
}
