namespace LLFS.LionsChatApp.Application.Users.Create;

public class UserForCreationDto 
{

    public string UserName { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty;
    public bool IsAdmin { get; set; } = false;
}
