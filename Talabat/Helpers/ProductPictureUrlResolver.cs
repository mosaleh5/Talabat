using AutoMapper;
using AutoMapper.Execution;
using Talabat.core.Entities;
using Talabat.DTOs;
using static System.Net.Mime.MediaTypeNames;

namespace Talabat.Helpers
{
    public class ProductPictureUrlResolver :IValueResolver<Product ,ProductToReturnDto ,string>
    {
        private readonly IConfiguration _configuration;

        public ProductPictureUrlResolver(IConfiguration configuration)
        {
            _configuration = configuration;
        }
        public string Resolve(Product source, ProductToReturnDto destination, string destMember, ResolutionContext context)
        {
            if (!string.IsNullOrEmpty(source.PictureUrl))
            {
                string imgUrl = $"{_configuration["BaseUrl"]}/{source.PictureUrl}";
                return imgUrl;
            }

            //images/products/sb-ang1.png

            //C: \Users\wwwmo\source\repos\Talabat\Talabat\wwwroot\images\products\hat - core1.png
            return null;
        }
    }
}
