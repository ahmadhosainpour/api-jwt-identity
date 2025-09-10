using AutoMapper;
using DotNetAuth.Domain.Constracts;
using DotNetAuth.Domain.Entities;

public class MappingProfile : Profile
{
    public MappingProfile()
    {
        // Map UserRegisterRequest to ApplicationUser
        CreateMap<UserRegisterRequest, ApplicationUser>()
            .ForMember(dest => dest.UserName, opt => opt.MapFrom(src => src.FirstName))
            .ForMember(dest => dest.Email, opt => opt.MapFrom(src => src.Email));
        // Add other properties as needed
        CreateMap<ApplicationUser, UserResponse>()
           .ForMember(dest => dest.FirstName, opt => opt.MapFrom(src => src.UserName))
           .ForMember(dest => dest.Email, opt => opt.MapFrom(src => src.Email));
        CreateMap<ApplicationUser, CurrentUserResponse>()
   
       .ForMember(dest => dest.FirstName, opt => opt.MapFrom(src => src.UserName))
       .ForMember(dest => dest.Email, opt => opt.MapFrom(src => src.Email));
    }
}
