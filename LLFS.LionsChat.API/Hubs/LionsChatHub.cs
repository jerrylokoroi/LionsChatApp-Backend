using LLFS.LionsChat.Domain.Response;
using LLFS.LionsChat.Domain.Contracts;
using LLFS.LionsChat.Domain.Models;
using Microsoft.AspNetCore.SignalR;
using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using LLFS.LionsChat.Data.Repository;

namespace LLFS.LionsChat.API.Hubs;

public class LionsChatHub : Hub
{
    private readonly IMessageRepository _messageRepository;
    private readonly IUserRepository _userRepository;
    private readonly IChatroomRepository _chatroomRepository;

	public LionsChatHub(IMessageRepository messageRepository, IUserRepository userRepository, IChatroomRepository chatroomRepository)
    {
        _messageRepository = messageRepository;
        _userRepository = userRepository;
		_chatroomRepository = chatroomRepository;
	}

    public async Task SendMessage(string chatroomId, string userId, string message)
    {
		var chatroom = await _chatroomRepository.GetChatroomByIdAsync(Guid.Parse(chatroomId));
		if (chatroom == null)
		{
			await Clients.Caller.SendAsync("ChatroomNotFound");
			return;
		}

		var user = await _userRepository.GetUserByIdAsync(Guid.Parse(userId));
        if (user == null)
        {
            throw new Exception("User not found.");
        }

        var messageEntity = new Message
        {
            Id = Guid.NewGuid(),
            Content = message,
            CreatedById = Guid.Parse(userId),
            CreatedAt = DateTimeOffset.UtcNow
        };

        await _messageRepository.AddMessageAsync(messageEntity);
        await Clients.Group(chatroomId).SendAsync("ReceiveMessage", new MessageResponse
        {
            Text = message,
            UserId = Guid.Parse(userId),
            UserName = user.UserName,
            CreatedAt = DateTimeOffset.UtcNow
        });
    }

    [Authorize]
	public async Task JoinChatroom(string chatroomId)
	{
		var chatroom = await _chatroomRepository.GetChatroomByIdAsync(Guid.Parse(chatroomId));
		if (chatroom == null)
		{
			await Clients.Caller.SendAsync("ChatroomNotFound");
			return;
		}

		await Groups.AddToGroupAsync(Context.ConnectionId, chatroomId);
		Console.WriteLine($"User {Context.ConnectionId} joined chatroom {chatroomId}");

		Context.Items["chatroomId"] = chatroomId;

		var userId = Context.User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
		if (userId != null)
		{
			var user = await _userRepository.GetUserByIdAsync(Guid.Parse(userId));
			if (user != null)
			{
				Console.WriteLine($"User {user.UserName} joined chatroom {chatroomId}");
				await Clients.Group(chatroomId).SendAsync("UserJoined", user.UserName);
			}
		}

		var fromDate = DateTimeOffset.UtcNow.AddDays(-3);
		var messages = await _messageRepository.GetMessagesByChatroomIdAndDateAsync(Guid.Parse(chatroomId), fromDate);
		Console.WriteLine($"Fetched {messages.Count} messages for chatroom {chatroomId} from the last 3 days");
		await Clients.Caller.SendAsync("LoadMessages", messages);
	}

	public async Task LeaveChatroom(string chatroomId)
    {
        var userId = Context.User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        if (userId != null)
        {
            var user = await _userRepository.GetUserByIdAsync(Guid.Parse(userId));
            if (user != null)
            {
                Console.WriteLine($"User {user.UserName} left chatroom {chatroomId}");
                await Clients.Group(chatroomId).SendAsync("UserLeft", user.UserName);
            }
        }
        await Groups.RemoveFromGroupAsync(Context.ConnectionId, chatroomId);
    }

    public override async Task OnDisconnectedAsync(Exception exception)
    {
        if (Context.Items.TryGetValue("chatroomId", out var chatroomIdObj))
        {
            string chatroomId = chatroomIdObj as string;
            if (chatroomId != null)
            {
                var userId = Context.User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
                if (userId != null)
                {
                    var user = await _userRepository.GetUserByIdAsync(Guid.Parse(userId));
                    if (user != null)
                    {
                        Console.WriteLine($"User {user.UserName} left chatroom {chatroomId}");
                        await Clients.Group(chatroomId).SendAsync("UserLeft", user.UserName);
                    }
                }
            }
        }
        await base.OnDisconnectedAsync(exception);
    }

	public async Task DeleteGroup(string groupId)
	{
		await Clients.Group(groupId).SendAsync("GroupDeleted", groupId);
	}
}