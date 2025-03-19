using AutoMapper;
using LLFS.LionsChat.Application.Chatrooms.Profiles;
using LLFS.LionsChat.Domain.Contracts;
using MediatR;

namespace LLFS.LionsChat.Application.Chatrooms.Get;

public class GetChatroomByIdQueryHandler : IRequestHandler<GetChatroomByIdQuery, ChatroomDto?>
{
    private readonly IChatroomRepository _chatroomRepository;
    private readonly IMapper _mapper;
    public GetChatroomByIdQueryHandler(IChatroomRepository chatroomRepository, IMapper mapper)
    {
        _chatroomRepository = chatroomRepository;
        _mapper = mapper;
    }
    public async Task<ChatroomDto?> Handle(GetChatroomByIdQuery request, CancellationToken cancellationToken)
    {
        var chatroom = await _chatroomRepository.GetChatroomByIdAsync(request.Id);
        return _mapper.Map<ChatroomDto?>(chatroom);
    }
}