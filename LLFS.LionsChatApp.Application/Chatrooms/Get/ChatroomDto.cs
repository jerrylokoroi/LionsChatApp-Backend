namespace LLFS.LionsChat.Application.Chatrooms.Profiles;

public class ChatroomDto
{
    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public List<string>? Members { get; set; } = null;
}
