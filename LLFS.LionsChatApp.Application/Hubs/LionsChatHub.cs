using LLFS.LionsChat.Domain.Contracts;
using LLFS.LionsChat.Domain.Models;
using Microsoft.AspNetCore.SignalR;
using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using LLFS.LionsChatApp.Application.Response;
using LLFS.LionsChat.Application.Messages.Services;
using MediatR;
using LLFS.LionsChat.Application.Messages.Send;

namespace LLFS.LionsChat.Application.Hubs;

public class LionsChatHub : Hub
{
	private readonly ChatService _chatService;
	private readonly IMediator _mediator;

	public LionsChatHub(ChatService chatService, IMediator mediator)
	{
		_chatService = chatService;
		_mediator = mediator;
	}

	private Guid? GetUserId()
	{
		var userId = Context.User?.FindFirst(ClaimTypes.NameIdentifier)?.Value;
		return userId != null ? Guid.Parse(userId) : null;
	}

	public async Task SendMessage(Guid chatroomId, Guid userId, string message)
	{
		var messageResponse = await _mediator.Send(new SendMessageCommand(chatroomId, userId, message));
		if (messageResponse == null)
		{
			await Clients.Caller.SendAsync("Error", "Chatroom or user not found.");
			return;
		}

		await Clients.Group(chatroomId.ToString()).SendAsync("ReceiveMessage", messageResponse);
	}

	[Authorize]
	public async Task JoinChatroom(Guid chatroomId, Guid userId, string message)
	{
		if (!Guid.TryParse(chatroomId.ToString(), out var chatroomGuid))
		{
			await Clients.Caller.SendAsync("InvalidRequest", "Invalid chatroom ID.");
			return;
		}

		var messageResponse = await _mediator.Send(new SendMessageCommand(chatroomId, userId, message));
		if (messageResponse == null)
		{
			await Clients.Caller.SendAsync("ChatroomNotFound");
			return;
		}

		await Groups.AddToGroupAsync(Context.ConnectionId, chatroomId.ToString());
		Context.Items["chatroomId"] = chatroomId;

		await Clients.Group(chatroomId.ToString()).SendAsync("UserJoined", userId.ToString());

		var messages = await _mediator.Send(new GetRecentMessagesQuery());
		await Clients.Caller.SendAsync("LoadMessages", messages);
	}

	public async Task LeaveChatroom(string chatroomId)
	{
		var userId = GetUserId();
		if (userId.HasValue)
		{
			await Clients.Group(chatroomId).SendAsync("UserLeft", userId.Value.ToString());
		}

		await Groups.RemoveFromGroupAsync(Context.ConnectionId, chatroomId);
	}

	public override async Task OnDisconnectedAsync(Exception exception)
	{
		if (Context.Items.TryGetValue("chatroomId", out var chatroomIdObj))
		{
			if (chatroomIdObj is string chatroomId)
			{
				var userId = GetUserId();
				if (userId.HasValue)
				{
					await Clients.Group(chatroomId).SendAsync("UserLeft", userId.Value.ToString());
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