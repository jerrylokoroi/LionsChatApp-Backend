using LLFS.LionsChatApp.Application.Response;
using MediatR;

namespace LLFS.LionsChat.Application.Users.Get;

public class LoginUserCommand : IRequest<LoginResponse>
{
    public string UserName { get; }
    public string Password { get; }

    public LoginUserCommand(string userName, string password)
    {
        UserName = userName;
        Password = password;
    }
}
