using LLFS.LionsChat.Domain.Contracts;
using LLFS.LionsChat.Domain.Models;
using Microsoft.AspNetCore.SignalR;

namespace LLFS.LionsChat.API.Hubs;

public class LionsChatHub : Hub
{
	private readonly IMessageRepository _messageRepository;

	public LionsChatHub(IMessageRepository messageRepository)
	{
		_messageRepository = messageRepository;
	}

	public async Task SendMessage(string chatroomId, string user, string message)
	{
		var messageEntity = new Message
		{
			Id = Guid.Parse(chatroomId),
			Content = message,
			CreatedById = Guid.Parse(user),
			CreatedAt = DateTimeOffset.UtcNow
		};

		await _messageRepository.AddMessageAsync(messageEntity);
		await Clients.Group(chatroomId).SendAsync("ReceiveMessage", user, message);
	}

	public async Task JoinChatroom(string chatroomId)
	{
		await Groups.AddToGroupAsync(Context.ConnectionId, chatroomId);
		var messages = await _messageRepository.GetMessagesByChatroomIdAsync(Guid.Parse(chatroomId));
		await Clients.Caller.SendAsync("LoadMessages", messages);
	}

	public async Task LeaveChatroom(string chatroomId)
	{
		await Groups.RemoveFromGroupAsync(Context.ConnectionId, chatroomId);
	}
}