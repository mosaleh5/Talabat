using AutoMapper;
using Talabat.core.Entities;
using Talabat.core.Entities.Identity;
using Talabat.DTOs;

namespace Talabat.Helpers
{
    public class MappingProfiles:Profile
    {
        public MappingProfiles()
        {
            CreateMap<Product, ProductToReturnDto>()
                .ForMember(dest => dest.ProductBrand , options =>options.MapFrom(src =>src.ProductBrand.Name))
                .ForMember(dest => dest.ProductType , options =>options.MapFrom(src =>src.ProductType.Name))
                .ForMember(dest => dest.PictureUrl , options =>options.MapFrom<ProductPictureUrlResolver>());
            CreateMap<Address, AddressDto>().ReverseMap();
            CreateMap<CustomerBasketDto, CustomerBasket>();
            CreateMap<BasketItemDto, BasketItem>();

        }
    }
}
