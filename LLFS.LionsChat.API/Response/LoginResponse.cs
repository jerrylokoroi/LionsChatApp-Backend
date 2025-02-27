using LLFS.LionsChat.Domain.Users;

namespace LLFS.LionsChat.API.Response;

public class LoginResponse
{
	public string Token { get; set; }
	public User User { get; set; }
	public bool IsAdmin { get; set; }
}