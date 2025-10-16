using AutoMapper;
using Talabat.core.Entities;
using Talabat.core.Entities.Identity;
using Talabat.core.Entities.Order_Aggregate;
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
            CreateMap<core.Entities.Order_Aggregate.Address, AddressDto>().ReverseMap();
            CreateMap<CustomerBasketDto, CustomerBasket>().ReverseMap();
            CreateMap<BasketItemDto, BasketItem>().ReverseMap();
            CreateMap<OrderDto, Order>().ReverseMap();
            CreateMap<Order, OrderToReturnDto>()
                .ForMember(d => d.DeliveryMethod ,O=>O.MapFrom(src=>src.DeliveryMethod.ShortName))
                .ForMember(d => d.DeliveryMethodCost ,O=>O.MapFrom(src=>src.DeliveryMethod.Cost));
            CreateMap<OrderItem, OrderItemDto>()
                .ForMember(d => d.ProductId, O => O.MapFrom(src => src.Product.ProductId))
                .ForMember(d => d.ProductName, O => O.MapFrom(src => src.Product.ProductName))
                .ForMember(d => d.PictureUrl, O => O.MapFrom(src => src.Product.PictureUrl))
                .ForMember(d => d.PictureUrl, O => O.MapFrom<OrderItemPictureUrlResolver>());
                

        }
    }
}
