using AutoMapper;
using LLFS.LionsChat.Application.Messages.Get;
using LLFS.LionsChat.Domain.Models;

namespace LLFS.LionsChat.Application.Messages.Profiles;

public class MessageToMessageDtoProfile : Profile
{
	public MessageToMessageDtoProfile()
	{
		CreateMap<Message, MessageDto>()
			.ForMember(dest => dest.UserName, opt => opt.Ignore());
	}
}