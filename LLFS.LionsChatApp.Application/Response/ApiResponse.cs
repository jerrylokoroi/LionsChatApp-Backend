namespace LLFS.LionsChatApp.Application.Response;

public class ApiResponse<T>
{
	public string Message { get; set; } = string.Empty;
	public T Data { get; set; } = default;
    public List<string> Errors { get; set; } = new List<string>();
}