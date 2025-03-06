using LLFS.LionsChatApp.Application.Users.Create;

namespace LLFS.LionsChatApp.Application.Response;

public class LoginResponse
{
    public string Token { get; set; } = string.Empty;
    public UserDto UserDto { get; set; } = new UserDto();  
    public bool IsAdmin { get; set; }
}