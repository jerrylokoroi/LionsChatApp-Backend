using LLFS.LionsChat.Data.DbContexts;
using LLFS.LionsChat.Domain.Contracts;
using LLFS.LionsChat.Domain.Models;
using Microsoft.EntityFrameworkCore;

namespace LLFS.LionsChat.Data.Repository;

public class MessageRepository : IMessageRepository
{
	private readonly LionsChatDbContext _context;

	public MessageRepository(LionsChatDbContext context)
	{
		_context = context;
	}

	public async Task AddMessageAsync(Message message)
	{
		await _context.Messages.AddAsync(message);
	}

    public async Task<List<Message>> GetMessagesByChatroomIdAsync(Guid chatroomId)
    {
        return await _context.Messages
            .Where(m => m.ChatroomId == chatroomId)
            .OrderBy(m => m.CreatedAt)
            .ToListAsync();
    }

    public async Task<List<Message>> GetMessagesByChatroomIdAndDateAsync(Guid chatroomId, DateTimeOffset fromDate)
    {
        return await _context.Messages
            .Where(m => m.ChatroomId == chatroomId && m.CreatedAt >= fromDate)
            .OrderBy(m => m.CreatedAt)
            .ToListAsync();
    }

	public async Task<bool> SaveChangesAsync()
	{
		return (await _context.SaveChangesAsync() > 0);
	}
}