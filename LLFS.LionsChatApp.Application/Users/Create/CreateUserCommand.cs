using LLFS.LionsChatApp.Application.Users.Create;
using MediatR;
using System.Net;
using System.Security.Principal;

namespace LLFS.LionsChat.Application.Users.Create;

public class CreateUserCommand : IRequest<UserForCreationDto>
{
    public UserForCreationDto UserForCreationDto { get; set; }
    public CreateUserCommand(UserForCreationDto userForCreationDto)
    {
        UserForCreationDto = userForCreationDto;    
    }
}
