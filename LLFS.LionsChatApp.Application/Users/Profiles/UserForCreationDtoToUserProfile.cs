using AutoMapper;
using LLFS.LionsChat.Domain.Models;
using LLFS.LionsChatApp.Application.Users.Create;

namespace LLFS.LionsChatApp.Application.Users.Profiles;

public class UserForCreationDtoToUserProfile : Profile
{
    public UserForCreationDtoToUserProfile()
    {
        CreateMap<UserForCreationDto, User>()
                   .ForMember(dest => dest.PasswordHash, opt => opt.Ignore())
                   .ForMember(dest => dest.PasswordSalt, opt => opt.Ignore())
                   .ForMember(dest => dest.Id, opt => opt.Ignore())
                   .ReverseMap();

        CreateMap<User, UserForCreationDto>();
    }
}
