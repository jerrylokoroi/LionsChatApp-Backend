using LLFS.LionsChatApp.Application.Response;
using MediatR;

namespace LLFS.LionsChat.Application.Users.Services;

public class LoginCommand : IRequest<LoginResponse>
{
    public string UserName { get; }
    public string Password { get; }

    public LoginCommand(string userName, string password)
    {
        UserName = userName;
        Password = password;
    }
}
