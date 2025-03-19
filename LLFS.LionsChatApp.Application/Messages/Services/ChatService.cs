using LLFS.LionsChat.Domain.Contracts;
using LLFS.LionsChat.Domain.Models;
using LLFS.LionsChatApp.Application.Response;

namespace LLFS.LionsChat.Application.Messages.Services;

public class ChatService : IChatService
{
	private readonly IMessageRepository _messageRepository;
	private readonly IUserRepository _userRepository;
	private readonly IChatroomRepository _chatroomRepository;

	public ChatService(IMessageRepository messageRepository, IUserRepository userRepository, IChatroomRepository chatroomRepository)
	{
		_messageRepository = messageRepository;
		_userRepository = userRepository;
	}

	public async Task<MessageResponse?> CreateMessageAsync(Guid chatroomId, Guid userId, string message)
	{
		var chatroom = await _chatroomRepository.GetChatroomByIdAsync(chatroomId);
		if (chatroom == null) return null;

		var user = await _userRepository.GetUserByIdAsync(userId);
		if (user == null) return null;

		var messageEntity = new Message
		{
			Id = Guid.NewGuid(),
			Content = message,
			CreatedById = userId,
			CreatedAt = DateTimeOffset.UtcNow
		};

		await _messageRepository.AddMessageAsync(messageEntity);

		return new MessageResponse
		{
			Text = message,
			UserId = userId,
			UserName = user.UserName,
			CreatedAt = DateTimeOffset.UtcNow
		};
	}

	public async Task<List<Message>> GetRecentMessages(Guid chatroomId)
	{
		var fromDate = DateTimeOffset.UtcNow.AddDays(-3);
		return await _messageRepository.GetMessagesByChatroomIdAndDateAsync(chatroomId, fromDate);
	}
}