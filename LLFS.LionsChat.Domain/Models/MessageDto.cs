namespace LLFS.LionsChat.Domain.Models;

public class MessageDto
{
	public Guid Id { get; set; }
	public Guid ChatroomId { get; set; }
	public string Content { get; set; }
	public DateTimeOffset CreatedAt { get; set; }
	public Guid CreatedById { get; set; }
	public string UserName { get; set; }
}