using FluentValidation;

namespace LLFS.LionsChat.Application.Chatrooms.Create;

public class CreateChatroomValidator : AbstractValidator<ChatroomForCreationDto>
{
    public CreateChatroomValidator() 
    {
        RuleFor(x => x.Name)
            .NotEmpty().WithMessage("Name of the chatroom is required.")
            .MaximumLength(50);
    }
}
