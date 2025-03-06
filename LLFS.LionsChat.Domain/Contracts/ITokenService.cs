using LLFS.LionsChat.Domain.Models;

namespace LLFS.LionsChat.Domain.Contracts;

public interface ITokenService
{
	string GenerateToken(User user);
}