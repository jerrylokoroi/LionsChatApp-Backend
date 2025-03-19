using MediatR;

namespace LLFS.LionsChat.Application.Messages.Get;

public class GetMessagesByChatroomIdQuery : IRequest<List<MessageDto>>
{
	public Guid ChatroomId { get; set; }
}