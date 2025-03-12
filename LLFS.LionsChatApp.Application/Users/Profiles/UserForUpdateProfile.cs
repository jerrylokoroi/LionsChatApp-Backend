using AutoMapper;
using LLFS.LionsChat.Application.Users.Update;
using LLFS.LionsChat.Domain.Models;

namespace LLFS.LionsChat.Application.Users.Profiles;

public class UserForUpdateProfile : Profile
{
    public UserForUpdateProfile()
    {
        CreateMap<UserForUpdateDto, User>()
            .ForMember(dest => dest.Id, opt => opt.Ignore()); // Prevents changing the User's ID
    }
}
