using AutoMapper;
using LLFS.LionsChatApp.Application.User.Create;

namespace LLFS.LionsChatApp.Application.Users.Profiles;

public class UserDtoToUserProfile : Profile
{
    public UserDtoToUserProfile() 
    {
        CreateMap<UserForCreationDto, LionsChat.Domain.Models.User>();
        CreateMap<LionsChat.Domain.Models.User, UserForCreationDto>();
    }
}
