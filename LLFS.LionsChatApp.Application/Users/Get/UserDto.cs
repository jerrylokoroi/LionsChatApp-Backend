namespace LLFS.LionsChatApp.Application.Users.Get;

public class UserDto
{
    public string UserName { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty;
    public bool IsAdmin { get; set; }
}

