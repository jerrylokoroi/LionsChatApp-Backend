using FluentValidation;
using LLFS.LionsChat.Domain.Contracts;
using MediatR;

namespace LLFS.LionsChat.Application.Users.Update;

public class UpdateUserRoleCommandHandler : IRequestHandler<UpdateUserRoleCommand, bool>
{
    private readonly IUserRepository _userRepository;
    private readonly IValidator<UpdateUserRoleCommand> _validator;

    public UpdateUserRoleCommandHandler(IUserRepository userRepository, IValidator<UpdateUserRoleCommand> validator)
    {
        _userRepository = userRepository;
        _validator = validator;
    }

    public async Task<bool> Handle(UpdateUserRoleCommand request, CancellationToken cancellationToken)
    {
        var user = await _userRepository.GetUserByUserNameAsync(request.UserName);
        if (user == null) return false;

        user.IsAdmin = request.IsAdmin;
        await _userRepository.UpdateUserAsync(user);
        return true;
    }
}
