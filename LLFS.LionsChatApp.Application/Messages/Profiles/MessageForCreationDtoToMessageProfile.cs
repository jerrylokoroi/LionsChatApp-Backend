using AutoMapper;
using LLFS.LionsChat.Application.Messages.Create;
using LLFS.LionsChat.Domain.Models;

namespace LLFS.LionsChat.Application.Messages.Profiles;

public class MessageForCreationDtoToMessageProfile : Profile
{
	public MessageForCreationDtoToMessageProfile()
	{
		CreateMap<MessageForCreationDto, Message>()
			.ForMember(dest => dest.Id, opt => opt.Ignore());

		CreateMap<CreateMessageCommand, Message>()
			.ForMember(dest => dest.Id, opt => opt.Ignore())
			.ForMember(dest => dest.ChatroomId, opt => opt.MapFrom(src => src.ChatroomId))
			.ForMember(dest => dest.Content, opt => opt.MapFrom(src => src.Content))
			.ForMember(dest => dest.CreatedById, opt => opt.MapFrom(src => src.UserId))
			.ForMember(dest => dest.CreatedAt, opt => opt.Ignore()); 

		CreateMap<Message, MessageForCreationDto>();
	}
}