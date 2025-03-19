using LLFS.LionsChat.Application.Messages.Get;
using MediatR;

namespace LLFS.LionsChat.Application.Messages.Create;

public class CreateMessageCommand : IRequest<MessageForCreationDto>
{
	public Guid ChatroomId { get; set; }
	public Guid UserId { get; set; }
	public string Content { get; set; } = string.Empty;
}