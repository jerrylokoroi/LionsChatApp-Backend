using LLFS.LionsChat.Application.Chatrooms.Profiles;
using MediatR;

namespace LLFS.LionsChat.Application.Chatrooms.Get;

public class GetChatroomByIdQuery : IRequest<ChatroomDto?>
{
    public Guid Id { get; set; }
}
