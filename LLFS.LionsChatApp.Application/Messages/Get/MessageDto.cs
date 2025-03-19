namespace LLFS.LionsChat.Application.Messages.Get;

public class MessageDto
{
	public Guid Id { get; set; }
	public Guid ChatroomId { get; set; }
	public string Content { get; set; } = string.Empty;
	public DateTimeOffset CreatedAt { get; set; }
	public Guid CreatedById { get; set; }
	public string UserName { get; set; } = string.Empty;
}