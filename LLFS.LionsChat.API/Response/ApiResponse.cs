namespace LLFS.LionsChat.API.Response;

public class ApiResponse<T>
{
	public string Message { get; set; }
	public T Data { get; set; } = default;
}