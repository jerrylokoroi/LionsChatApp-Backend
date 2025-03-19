using AutoMapper;
using LLFS.LionsChat.Application.Chatrooms.Profiles;
using LLFS.LionsChat.Domain.Contracts;
using MediatR;

namespace LLFS.LionsChat.Application.Chatrooms.Get;

public class GetAllChatroomsQuery : IRequest<List<ChatroomDto>> { }

