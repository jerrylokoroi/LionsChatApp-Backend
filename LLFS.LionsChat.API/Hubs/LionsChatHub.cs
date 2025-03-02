using LLFS.LionsChat.Domain.Response;
using LLFS.LionsChat.Domain.Contracts;
using LLFS.LionsChat.Domain.Models;
using Microsoft.AspNetCore.SignalR;
using System.Security.Claims;
using LLFS.LionsChat.Domain.Users;

namespace LLFS.LionsChat.API.Hubs;

public class LionsChatHub : Hub
{
    private readonly IMessageRepository _messageRepository;
    private readonly IUserRepository _userRepository;

    public LionsChatHub(IMessageRepository messageRepository, IUserRepository userRepository)
    {
        _messageRepository = messageRepository;
        _userRepository = userRepository;
    }

    public async Task SendMessage(string chatroomId, string userId, string message)
    {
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
            UserName = user.UserName
        });
    }
    public async Task JoinChatroom(string chatroomId)
    {
        await Groups.AddToGroupAsync(Context.ConnectionId, chatroomId);

        var userId = Context.User?.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        var user = await _userRepository.GetUserByIdAsync(Guid.Parse(userId));

        if (user != null)
        {
            await Clients.Group(chatroomId).SendAsync("ReceiveMessage", "System", $"{user.UserName} has joined the chat.");
        }

        var messages = await _messageRepository.GetMessagesByChatroomIdAsync(Guid.Parse(chatroomId));
        Console.WriteLine($"Fetched {messages.Count} messages for chatroom {chatroomId}");
        await Clients.Caller.SendAsync("LoadMessages", messages);
    }

    public async Task LeaveChatroom(string chatroomId)
    {
        var userId = Context.User?.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        var user = await _userRepository.GetUserByIdAsync(Guid.Parse(userId));

        if (user != null)
        {
            await Clients.Group(chatroomId).SendAsync("ReceiveMessage", "System", $"{user.UserName} has left the chat.");
        }

        await Groups.RemoveFromGroupAsync(Context.ConnectionId, chatroomId);
    }
}