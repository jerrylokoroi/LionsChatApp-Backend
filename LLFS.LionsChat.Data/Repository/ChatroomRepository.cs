using LLFS.LionsChat.Data.DbContexts;
using LLFS.LionsChat.Domain.Contracts;
using LLFS.LionsChat.Domain.Models;
using Microsoft.EntityFrameworkCore;

namespace LLFS.LionsChat.Data.Repository;

public class ChatroomRepository : IChatroomRepository
{
	public readonly LionsChatDbContext _lionsChatDbContext;

	public ChatroomRepository(LionsChatDbContext lionsChatDbContext)
	{
		_lionsChatDbContext = lionsChatDbContext;
	}

	public async Task<List<Chatroom>> GetAllChatroomsAsync()
	{
		return await _lionsChatDbContext.Chatrooms.ToListAsync();
	}

	public async Task<Chatroom?> GetChatroomByIdAsync(Guid id)
	{
		return await _lionsChatDbContext.Chatrooms.FindAsync(id);
	}

	public async Task AddChatroomAsync(Chatroom chatroom)
	{
		await _lionsChatDbContext.Chatrooms.AddAsync(chatroom);
		await _lionsChatDbContext.SaveChangesAsync();
	}

	public async Task<bool> ChatroomExistsAsync(string name)
	{
		return await _lionsChatDbContext.Chatrooms.AnyAsync(c => c.Name == name);
	}

	public async Task DeleteChatroom(Chatroom chatroom)
	{
		_lionsChatDbContext.Chatrooms.Remove(chatroom);
		await _lionsChatDbContext.SaveChangesAsync();
	}
}