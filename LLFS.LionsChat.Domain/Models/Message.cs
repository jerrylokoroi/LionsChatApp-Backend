using LLFS.LionsChat.Domain.Base;

namespace LLFS.LionsChat.Domain.Models;

public class Message : BaseEntity
{
    public Guid ChatroomId { get; set; }
    public string Content { get; set; } = string.Empty;
    public Chatroom Chatroom { get; set; }
}
