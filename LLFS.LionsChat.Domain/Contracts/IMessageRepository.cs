using LLFS.LionsChat.Domain.Models;
using LLFS.LionsChat.Domain.Response;

namespace LLFS.LionsChat.Domain.Contracts;

public interface IMessageRepository
{
	Task AddMessageAsync(Message message);
	Task<List<MessageResponse>> GetMessagesByChatroomIdAsync(Guid chatroomId);
	Task<List<MessageResponse>> GetMessagesByChatroomIdAndDateAsync(Guid chatroomId, DateTimeOffset fromDate);
}