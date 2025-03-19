using LLFS.LionsChatApp.Application.Response;
using MediatR;

namespace LLFS.LionsChat.Application.Messages.Send;

public class SendMessageCommand : IRequest<MessageResponse?>
{
	public Guid ChatroomId { get; set; }
	public Guid UserId { get; set; }
	public string Message { get; set; }

	public SendMessageCommand(Guid chatroomId, Guid userId, string message)
	{
		ChatroomId = chatroomId;
		UserId = userId;
		Message = message;
	}
}