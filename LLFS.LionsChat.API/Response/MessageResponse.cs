namespace LLFS.LionsChat.API.Response;

public class MessageResponse
{
	public string Text { get; set; } = string.Empty;
	public Guid UserId { get; set; }
}