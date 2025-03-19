using AutoMapper;
using LLFS.LionsChat.Domain.Contracts;
using MediatR;

namespace LLFS.LionsChat.Application.Messages.Get;

public class GetMessagesByChatroomIdQueryHandler : IRequestHandler<GetMessagesByChatroomIdQuery, List<MessageDto>>
{
	private readonly IMessageRepository _messageRepository;
	private readonly IUserRepository _userRepository;
	private readonly IMapper _mapper;

	public GetMessagesByChatroomIdQueryHandler(
		IMessageRepository messageRepository,
		IUserRepository userRepository,
		IMapper mapper)
	{
		_messageRepository = messageRepository ?? throw new ArgumentNullException(nameof(messageRepository));
		_userRepository = userRepository ?? throw new ArgumentNullException(nameof(userRepository));
		_mapper = mapper ?? throw new ArgumentNullException(nameof(mapper));
	}

	public async Task<List<MessageDto>> Handle(GetMessagesByChatroomIdQuery request, CancellationToken cancellationToken)
	{
		var messagesByChatroomId = await _messageRepository.GetMessagesByChatroomIdAsync(request.ChatroomId);
		if (messagesByChatroomId == null || !messagesByChatroomId.Any())
		{
			return new List<MessageDto>();
		}

		var messageDtos = _mapper.Map<List<MessageDto>>(messagesByChatroomId);

		var userIds = messagesByChatroomId.Select(m => m.CreatedById).Distinct().ToList();
		var users = await _userRepository.GetUsersByIdsAsync(userIds);
		var userDict = users.ToDictionary(u => u.Id, u => u.UserName);

		foreach (var dto in messageDtos)
		{
			dto.UserName = userDict.TryGetValue(dto.CreatedById, out var userName) ? userName : "Unknown";
		}

		return messageDtos;
	}
}