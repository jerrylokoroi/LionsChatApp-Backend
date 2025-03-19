using MediatR;

namespace LLFS.LionsChat.Application.Chatrooms.Delete;

public class DeleteChatroomCommand : IRequest
{
    public Guid Id { get; set; }
}
