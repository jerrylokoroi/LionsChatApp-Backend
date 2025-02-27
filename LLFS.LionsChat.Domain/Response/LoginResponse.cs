using LLFS.LionsChat.Domain.Users;

namespace LLFS.LionsChat.Domain.Response;

public class LoginResponse
{
	public string Token { get; set; } = string.Empty;
	public User User { get; set; } = new User();
	public bool IsAdmin { get; set; }
}