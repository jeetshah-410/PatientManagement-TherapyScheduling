using AutoMapper;
using AyurSutra.API.DTOs.User;
using AyurSutra.API.Entities;

namespace AyurSutra.API.Mappings
{
    public class AutoMapperProfile : Profile
    {
        public AutoMapperProfile()
        {
            // User mappings
            CreateMap<User, UserDto>();
            CreateMap<CreateUserDto, User>()
                .ForMember(dest => dest.PasswordHash, opt => opt.Ignore());
            CreateMap<UpdateUserDto, User>();
        }
    }
}
