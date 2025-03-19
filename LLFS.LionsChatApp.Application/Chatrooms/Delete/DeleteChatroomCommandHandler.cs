using LLFS.LionsChat.Application.Hubs;
using LLFS.LionsChat.Domain.Contracts;
using MediatR;
using Microsoft.AspNetCore.SignalR;

namespace LLFS.LionsChat.Application.Chatrooms.Delete;

public class DeleteChatroomCommandHandler : IRequestHandler<DeleteChatroomCommand>
{
    private readonly IChatroomRepository _chatroomRepository;
    private readonly IHubContext<LionsChatHub> _hubContext;

    public DeleteChatroomCommandHandler(IChatroomRepository chatroomRepository, IHubContext<LionsChatHub> hubContext)
    {
        _chatroomRepository = chatroomRepository;
        _hubContext = hubContext;
    }

    public async Task Handle(DeleteChatroomCommand request, CancellationToken cancellationToken)
    {
        var chatroomId = await _chatroomRepository.GetChatroomByIdAsync(request.Id);
        if (chatroomId == null) throw new InvalidOperationException("Chatroom not found.");
        
        await _chatroomRepository.DeleteChatroom(chatroomId);
        await _hubContext.Clients.Group(request.Id.ToString()).SendAsync("GroupDeleted", request.Id.ToString()); 
    }
}
