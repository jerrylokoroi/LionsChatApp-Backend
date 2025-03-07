using AutoMapper;
using LLFS.LionsChatApp.Application.Users.Get;

namespace LLFS.LionsChatApp.Application.Users.Profiles;

public class UserToUserDtoProfile : Profile
{
    public UserToUserDtoProfile() 
    {
        CreateMap<LionsChat.Domain.Models.User, UserDto>();
    }
}
