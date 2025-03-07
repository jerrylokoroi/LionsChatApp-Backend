using LLFS.LionsChatApp.Application.Users.Create;
using MediatR;

namespace LLFS.LionsChat.Application.Users.Create;

public class CreateUserCommand : IRequest<UserForCreationDto>
{
    public string UserName { get; set; }
    public string Password { get; set; }

    public CreateUserCommand(string userName, string password)
    {
        UserName = userName;
        Password = password;
    }
}
