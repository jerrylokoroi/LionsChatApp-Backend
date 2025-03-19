using LLFS.LionsChat.Data.DbContexts;
using LLFS.LionsChat.Domain.Contracts;
using LLFS.LionsChat.Domain.Models;
using Microsoft.EntityFrameworkCore;

namespace LLFS.LionsChat.Data.Repository;

public class UserRepository : IUserRepository
{
    private LionsChatDbContext _context;

    public UserRepository(LionsChatDbContext context)
    {
        _context = context ?? throw new ArgumentNullException(nameof(context));
    }

    public async Task AddUserAsync(User user)
    {
        _context.Users.Add(user);
        await _context.SaveChangesAsync();
    }

    public async Task<IEnumerable<User>> GetAllUsersAsync()
    {
        return await _context.Users.ToListAsync();
    }

    public async Task<User?> GetUserByUserNameAsync(string userName)
    {
        return await _context.Users.FirstOrDefaultAsync(u => u.UserName == userName);
    }

    public async Task<bool> UserExistsAsync(string userName)
    {
        return await _context.Users.AnyAsync(u => u.UserName == userName);
    }

	public async Task UpdateUserAsync(User user)
	{
		_context.Users.Update(user);
		await _context.SaveChangesAsync();
	}

	public async Task<User?> GetUserByIdAsync(Guid userGuid)
	{
		return await _context.Users.FindAsync(userGuid);
	}

	public async Task<List<User>> SearchUsersAsync(string query)
	{
		if (string.IsNullOrWhiteSpace(query))
		{
			return new List<User>();
		}

		return await _context.Users
			.Where(u => u.UserName.ToLower().Contains(query.ToLower()))
			.ToListAsync();
	}

	public async Task<List<User>> GetUsersByIdsAsync(List<Guid> userIds)
	{
		return await _context.Users
			.Where(u => userIds.Contains(u.Id))
			.ToListAsync();
	}
}
