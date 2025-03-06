using LLFS.LionsChat.Domain.Base;

namespace LLFS.LionsChat.Domain.Models;

public class User : BaseEntity
{
    public string UserName { get; set; } = string.Empty;
    public string PasswordHash { get; set; } = string.Empty;
    public string PasswordSalt { get; set; } = string.Empty;
    public bool IsAdmin { get; set; } = false;
}