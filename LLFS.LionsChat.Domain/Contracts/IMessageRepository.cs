using LLFS.LionsChat.Domain.Models;

namespace LLFS.LionsChat.Domain.Contracts;

public interface IMessageRepository
{
	Task AddMessageAsync(Message message);
	Task<List<Message>> GetMessagesByChatroomIdAsync(Guid chatroomId);
	Task<List<Message>> GetMessagesByChatroomIdAndDateAsync(Guid chatroomId, DateTimeOffset fromDate);
	Task<bool> SaveChangesAsync();
}