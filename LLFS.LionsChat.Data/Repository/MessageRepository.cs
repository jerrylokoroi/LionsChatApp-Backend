using LLFS.LionsChat.Data.DbContexts;
using LLFS.LionsChat.Domain.Contracts;
using LLFS.LionsChat.Domain.Models;
using LLFS.LionsChat.Domain.Response;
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
		await _context.SaveChangesAsync();
	}

	public async Task<List<MessageResponse>> GetMessagesByChatroomIdAsync(Guid chatroomId)
	{
		return await _context.Messages
			.Where(m => m.ChatroomId == chatroomId)
			.OrderBy(m => m.CreatedAt)
			.Join(_context.Users,
				message => message.CreatedById,
				user => user.Id,
				(message, user) => new MessageResponse
				{
					Text = message.Content,
					UserId = message.CreatedById,
					UserName = user.UserName
				})
			.ToListAsync();
	}

	public async Task<List<MessageResponse>> GetMessagesByChatroomIdAndDateAsync(Guid chatroomId, DateTimeOffset fromDate)
	{
		return await _context.Messages
			.Where(m => m.ChatroomId == chatroomId && m.CreatedAt >= fromDate)
			.OrderBy(m => m.CreatedAt)
			.Join(_context.Users,
				message => message.CreatedById,
				user => user.Id,
				(message, user) => new MessageResponse
				{
					Text = message.Content,
					UserId = message.CreatedById,
					UserName = user.UserName
				})
			.ToListAsync();
	}
}