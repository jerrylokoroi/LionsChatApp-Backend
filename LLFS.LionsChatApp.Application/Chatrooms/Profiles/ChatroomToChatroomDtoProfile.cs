using AutoMapper;
using LLFS.LionsChat.Domain.Models;

namespace LLFS.LionsChat.Application.Chatrooms.Profiles;

public class ChatroomToChatroomDtoProfile : Profile
{
    public ChatroomToChatroomDtoProfile()
    {
        CreateMap<Chatroom, ChatroomDto>();

    }
}
