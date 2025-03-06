using AutoMapper;
using LLFS.LionsChat.Domain.Contracts;
using LLFS.LionsChatApp.Application.Response;

namespace LLFS.LionsChatApp.Application.Services;

public class MessageService : IMessageService
{
    private readonly IMessageRepository _messageRepository;
    private readonly IMapper _mapper;

    public MessageService(IMessageRepository messageRepository, IMapper mapper)
    {
        _messageRepository = messageRepository;
        _mapper = mapper;
    }

    public async Task<List<MessageResponse>> GetMessagesByChatroomIdAsync(Guid chatroomId)
    {
        var messages = await _messageRepository.GetMessagesByChatroomIdAsync(chatroomId);
        return _mapper.Map<List<MessageResponse>>(messages);
    }

    public async Task<List<MessageResponse>> GetMessagesByChatroomIdAndDateAsync(Guid chatroomId, DateTimeOffset fromDate)
    {
        var messages = await _messageRepository.GetMessagesByChatroomIdAndDateAsync(chatroomId, fromDate);
        return _mapper.Map<List<MessageResponse>>(messages);
    }
}
