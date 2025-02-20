using LLFS.LionsChat.Domain.Base;
using LLFS.LionsChat.Domain.Users;

namespace LLFS.LionsChat.Domain.Models;

public class Chatroom : BaseEntity
{
	public string Name { get; set; } = string.Empty;
	public List<User> Members { get; set; } = [];
    public List<Message> Messages { get; set; } = new();
}