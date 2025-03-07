using LLFS.LionsChatApp.Application.Users.Create;
using MediatR;

namespace LLFS.LionsChat.Application.Users.Create;

public class CreateUserCommandHandler : IRequestHandler<CreateUserCommand, UserForCreationDto>
{
    Task<UserForCreationDto> IRequestHandler<CreateUserCommand, UserForCreationDto>.Handle(CreateUserCommand request, CancellationToken cancellationToken)
    {
       return (Task<UserForCreationDto>)Task.CompletedTask;
    }
}
