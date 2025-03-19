using LLFS.LionsChat.Domain.Models;
using LLFS.LionsChatApp.Application.Response;

namespace LLFS.LionsChat.Application.Messages.Services;

public interface IChatService
{
	Task<MessageResponse?> CreateMessageAsync(Guid chatroomId, Guid userId, string message);
	Task<List<Message>> GetRecentMessages(Guid chatroomId);
}
