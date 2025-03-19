using AutoMapper;
using MediatR;
using LLFS.LionsChat.Domain.Contracts;
using LLFS.LionsChat.Domain.Models;
using LLFS.LionsChat.Application.Chatrooms.Profiles;
using FluentValidation;

namespace LLFS.LionsChat.Application.Chatrooms.Create;

public class CreateChatroomCommandHandler : IRequestHandler<CreateChatroomCommand, ChatroomForCreationDto>
{
    private readonly IChatroomRepository _chatroomRepository;
    private readonly IUserRepository _userRepository;
    private readonly IMapper _mapper;
    private readonly IValidator<ChatroomForCreationDto> _chatroomValidator;

    public CreateChatroomCommandHandler(IChatroomRepository chatroomRepository, IUserRepository userRepository, IMapper mapper, IValidator<ChatroomForCreationDto> chatroomValidator)
    {
        _chatroomRepository = chatroomRepository;
        _userRepository = userRepository;
        _mapper = mapper;
        _chatroomValidator = chatroomValidator;
    }

    public async Task<ChatroomForCreationDto> Handle(CreateChatroomCommand request, CancellationToken cancellationToken)
    {
        var chatroomForCreationDto = new ChatroomForCreationDto
        {
            Name = request.Name,
            Members = request.MemberUserNames?.Select(username => new ChatroomForCreationDto.MemberDto { UserName = username }).ToList()
        };

        var validationResult = await _chatroomValidator.ValidateAsync(chatroomForCreationDto);
        if (!validationResult.IsValid)
        {
            throw new ValidationException(validationResult.Errors);
        }

        if (await _chatroomRepository.ChatroomExistsAsync(request.Name))
            throw new InvalidOperationException("Chatroom already exists.");

        var chatroom = _mapper.Map<Chatroom>(request);
        chatroom.Members = new List<User>();

        if (request.MemberUserNames != null && request.MemberUserNames.Any())
        {
            foreach (var username in request.MemberUserNames)
            {
                var user = await _userRepository.GetUserByUserNameAsync(username);
                if (user == null)
                    throw new InvalidOperationException($"User '{username}' not found.");
                chatroom.Members.Add(user);
            }
        }

        await _chatroomRepository.AddChatroomAsync(chatroom);
        return _mapper.Map<ChatroomForCreationDto>(chatroom);
    }
}
