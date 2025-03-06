using AutoMapper;
using LLFS.LionsChatApp.Application.User.Create;
using LLFS.LionsChatApp.Application.Users.Create;

namespace LLFS.LionsChatApp.Application.Users.Profiles;

public class UserForCreationDtoToUserProfile : Profile
{
    public UserForCreationDtoToUserProfile()
    {
        CreateMap<UserForCreationDto, LionsChat.Domain.Models.User>()
                   .ForMember(dest => dest.PasswordHash, opt => opt.Ignore()) // Password is hashed manually
                   .ForMember(dest => dest.PasswordSalt, opt => opt.Ignore()) // Salt is generated manually
                   .ForMember(dest => dest.Id, opt => opt.Ignore()); // Ignore Id since it's set by the database

        CreateMap<LionsChat.Domain.Models.User, UserForCreationDto>();
        CreateMap<LionsChat.Domain.Models.User, UserDto>();

    }
}
