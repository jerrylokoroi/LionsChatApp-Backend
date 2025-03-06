namespace LLFS.LionsChatApp.Application.Response;

public class MessageResponse
{
	public string Text { get; set; } = string.Empty;
	public Guid UserId { get; set; }
	public string UserName { get; set; } = string.Empty;
	public DateTimeOffset CreatedAt { get; set; } = DateTimeOffset.Now;
}