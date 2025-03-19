using FluentValidation;

namespace LLFS.LionsChat.Application.Messages.Create;

public class CreateMessageCommandValidator : AbstractValidator<CreateMessageCommand>
{
	public CreateMessageCommandValidator()
	{
		RuleFor(x => x.Content)
			.NotEmpty()
			.WithMessage("Message content cannot be empty.");
	}
}