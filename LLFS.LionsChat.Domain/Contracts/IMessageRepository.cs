using LLFS.LionsChat.Domain.Models;

namespace LLFS.LionsChat.Domain.Contracts;

public interface IMessageRepository
{
	Task AddMessageAsync(Message message);
	Task<List<Message>> GetMessagesByChatroomIdAsync(Guid chatroomId);
}