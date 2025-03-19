using LLFS.LionsChat.Application.Chatrooms.Profiles;
using LLFS.LionsChat.Domain.Models;
using MediatR;

namespace LLFS.LionsChat.Application.Chatrooms.Create;

public class CreateChatroomCommand : IRequest<ChatroomForCreationDto>
{
    public string Name { get; set; } = string.Empty;
    public List<string>? MemberUserNames { get; set; } = null;
}