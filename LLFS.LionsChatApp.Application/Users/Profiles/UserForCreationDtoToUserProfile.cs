using AutoMapper;
using LLFS.LionsChatApp.Application.Users.Create;

namespace LLFS.LionsChatApp.Application.Users.Profiles;

public class UserForCreationDtoToUserProfile : Profile
{
    public UserForCreationDtoToUserProfile()
    {
        CreateMap<UserForCreationDto, LionsChat.Domain.Models.User>()
                   .ForMember(dest => dest.PasswordHash, opt => opt.Ignore()) 
                   .ForMember(dest => dest.PasswordSalt, opt => opt.Ignore()) 
                   .ForMember(dest => dest.Id, opt => opt.Ignore());

        CreateMap<LionsChat.Domain.Models.User, UserForCreationDto>();
    }
}
