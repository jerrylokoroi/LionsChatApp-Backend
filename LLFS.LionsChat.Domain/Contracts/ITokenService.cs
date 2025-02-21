using LLFS.LionsChat.Domain.Users;

namespace LLFS.LionsChat.Domain.Contracts;

public interface ITokenService
{
	string GenerateToken(User user);
}