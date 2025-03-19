using LLFS.LionsChatApp.Application.Response;

namespace LLFS.LionsChatApp.Application.Services;

public interface IMessageService
{
    Task<List<MessageResponse>> GetMessagesByChatroomIdAsync(Guid chatroomId);
    Task<List<MessageResponse>> GetMessagesByChatroomIdAndDateAsync(Guid chatroomId, DateTimeOffset fromDate);
}
