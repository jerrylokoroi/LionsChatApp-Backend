namespace LLFS.LionsChat.Domain.Response;

public class ApiResponse<T>
{
	public string Message { get; set; } = string.Empty;
	public T Data { get; set; } = default;
}