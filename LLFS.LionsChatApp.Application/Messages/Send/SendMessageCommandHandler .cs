using LLFS.LionsChat.Application.Messages.Services;
using LLFS.LionsChat.Domain.Models;
using LLFS.LionsChatApp.Application.Response;
using MediatR;

namespace LLFS.LionsChat.Application.Messages.Send;

public class SendMessageCommandHandler : IRequestHandler<SendMessageCommand, MessageResponse?>
{
	private readonly IChatService _chatService;

	public SendMessageCommandHandler(IChatService chatService)
	{
		_chatService = chatService;
	}

	public async Task<MessageResponse?> Handle(SendMessageCommand request, CancellationToken cancellationToken)
	{
		var messageResponse = await _chatService.CreateMessageAsync(request.ChatroomId, request.UserId, request.Message);
		return messageResponse;
	}
}