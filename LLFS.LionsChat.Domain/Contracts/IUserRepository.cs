using LLFS.LionsChat.Domain.Models;

namespace LLFS.LionsChat.Domain.Contracts
{
    public interface IUserRepository
    {
        Task<User?> GetUserByUserNameAsync(string userName);
        Task<IEnumerable<User>> GetAllUsersAsync();
        Task AddUserAsync(User user);
        Task<bool> UserExistsAsync(string userName);
		Task UpdateUserAsync(User user);
        Task<User?> GetUserByIdAsync(Guid userGuid);
		Task<List<User>> SearchUsersAsync(string query);
		Task<List<User>> GetUsersByIdsAsync(List<Guid> userIds);
	}
}