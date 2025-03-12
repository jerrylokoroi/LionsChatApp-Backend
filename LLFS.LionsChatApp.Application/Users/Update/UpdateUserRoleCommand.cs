using MediatR;

namespace LLFS.LionsChat.Application.Users.Update;

public class UpdateUserRoleCommand : IRequest<bool>
{
    public string UserName { get; }
    public bool IsAdmin { get; }

    public UpdateUserRoleCommand(string userName, bool isAdmin)
    {
        UserName = userName;
        IsAdmin = isAdmin;
    }
}
