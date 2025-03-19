using AutoMapper;
using LLFS.LionsChat.Application.Messages.Get;
using LLFS.LionsChat.Domain.Contracts;
using MediatR;

namespace LLFS.LionsChat.Application.Messages.Send;

public class GetRecentMessagesQueryHandler : IRequestHandler<GetRecentMessagesQuery, List<MessageDto>>
{
	private readonly IMessageRepository _messageRepository;
	private readonly IMapper _mapper;
	public GetRecentMessagesQueryHandler(IMessageRepository messageRepository, IMapper mapper)
	{
		_messageRepository = messageRepository;
		_mapper = mapper;
	}
	public async Task<List<MessageDto>> Handle(GetRecentMessagesQuery request, CancellationToken cancellationToken)
	{
		var messages = await _messageRepository.GetMessagesByChatroomIdAndDateAsync(request.ChatroomId, request.fromDate);
		return _mapper.Map<List<MessageDto>>(messages);
	}
}