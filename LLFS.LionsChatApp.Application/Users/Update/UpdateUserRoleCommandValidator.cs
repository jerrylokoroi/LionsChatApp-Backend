using FluentValidation;
using LLFS.LionsChat.Application.Users.Update;

namespace LLFS.LionsChat.Application.Users.Services;

public class UpdateUserRoleCommandValidator : AbstractValidator<UpdateUserRoleCommand>
{
    public UpdateUserRoleCommandValidator()
    {
        RuleFor(x => x.IsAdmin)
            .NotNull().WithMessage("Admin status must be specified.");
    }
}
