using LLFS.LionsChatApp.Application.Users.Get;
using MediatR;

namespace LLFS.LionsChat.Application.Users.Get;

public class GetUserByUserNameQuery : IRequest<UserDto>
{
    public string UserName { get; }

    public GetUserByUserNameQuery(string userName )
    {
        UserName = userName;
    }
}
