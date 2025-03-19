using AutoMapper;
using LLFS.LionsChat.Application.Chatrooms.Create;
using LLFS.LionsChat.Domain.Models;

namespace LLFS.LionsChat.Application.Chatrooms.Profiles;

public class ChatroomForCreationDtoToChatroomProfile : Profile
{
    public ChatroomForCreationDtoToChatroomProfile()
    {
        CreateMap<ChatroomForCreationDto, Chatroom>()
            .ForMember(dest => dest.Members, opt => opt.Ignore())
            .ForMember(dest => dest.Messages, opt => opt.Ignore());

        CreateMap<CreateChatroomCommand, Chatroom>()
            .ForMember(dest => dest.Members, opt => opt.Ignore())
            .ForMember(dest => dest.Messages, opt => opt.Ignore());

        CreateMap<Chatroom, ChatroomForCreationDto>()
            .ForMember(dest => dest.Members, opt => opt.MapFrom(src => src.Members.Select(m => m.UserName).ToList()));


    }
}
