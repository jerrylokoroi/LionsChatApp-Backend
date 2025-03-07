using AutoMapper;
using LLFS.LionsChat.Domain.Models;
using LLFS.LionsChatApp.Application.Users.Get;

namespace LLFS.LionsChatApp.Application.Users.Profiles;

public class UserToUserDtoProfile : Profile
{
    public UserToUserDtoProfile() 
    {
        CreateMap<User, UserDto>();
    }
}
