using AutoMapper;
using LLFS.LionsChat.Application.Chatrooms.Profiles;
using LLFS.LionsChat.Domain.Contracts;
using MediatR;

namespace LLFS.LionsChat.Application.Chatrooms.Get;

public class GetAllChatroomsQueryHandler : IRequestHandler<GetAllChatroomsQuery, List<ChatroomDto>>
{
    private readonly IChatroomRepository _chatroomRepository;
    private readonly IMapper _mapper;

    public GetAllChatroomsQueryHandler(IChatroomRepository chatroomRepository, IMapper mapper)
    {
        _chatroomRepository = chatroomRepository;
        _mapper = mapper;
    }

    public async Task<List<ChatroomDto>> Handle(GetAllChatroomsQuery request, CancellationToken cancellationToken)
    {
        var chatrooms = await _chatroomRepository.GetAllChatroomsAsync();
        return _mapper.Map<List<ChatroomDto>>(chatrooms);
    }
}
