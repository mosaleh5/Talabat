using AutoMapper;

namespace Talabat.Helpers
{
    public class MappingIdentityProfiles : Profile
    {
        public MappingIdentityProfiles()
        {
            CreateMap<core.Entities.Identity.Address, DTOs.AddressDto>().ReverseMap();
            CreateMap<core.Entities.Identity.AppUser, DTOs.UserDto>();
                           //.ForMember(dest => dest.Token, opt => opt.Ignore()); 
            

        }
    }
}
