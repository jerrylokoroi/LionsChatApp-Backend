using AutoMapper;
using LLFS.LionsChat.Application.Users.Update;
using LLFS.LionsChat.Domain.Models;

namespace LLFS.LionsChat.Application.Users.Profiles;

public class UserForUpdateDtoToUserProfile : Profile
{
    public UserForUpdateDtoToUserProfile()
    {
        CreateMap<UserForUpdateDto, User>()
            .ForMember(dest => dest.Id, opt => opt.Ignore());
    }
}
