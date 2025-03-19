using LLFS.LionsChat.Application.Messages.Get;
using MediatR;

namespace LLFS.LionsChat.Application.Messages.Send;

public class GetRecentMessagesQuery : IRequest<List<MessageDto>>
{
	public Guid ChatroomId { get; set; }
	public DateTimeOffset fromDate { get; set; }
}