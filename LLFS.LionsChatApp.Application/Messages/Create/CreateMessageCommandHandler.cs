using AutoMapper;
using FluentValidation;
using LLFS.LionsChat.Application.Hubs;
using LLFS.LionsChat.Domain.Contracts;
using LLFS.LionsChat.Domain.Models;
using LLFS.LionsChatApp.Application.Response;
using MediatR;
using Microsoft.AspNetCore.SignalR;

namespace LLFS.LionsChat.Application.Messages.Create;

public class CreateMessageCommandHandler : IRequestHandler<CreateMessageCommand, MessageForCreationDto>
{
	private readonly IMessageRepository _messageRepository;
	private readonly IUserRepository _userRepository;
	private readonly IHubContext<LionsChatHub> _hubContext;
	private readonly IValidator<CreateMessageCommand> _validator;
	private readonly IMapper _mapper;

	public CreateMessageCommandHandler(
		IMessageRepository messageRepository,
		IUserRepository userRepository,
		IHubContext<LionsChatHub> hubContext,
		IValidator<CreateMessageCommand> validator,
		IMapper mapper)
	{
		_messageRepository = messageRepository ?? throw new ArgumentNullException(nameof(messageRepository));
		_userRepository = userRepository ?? throw new ArgumentNullException(nameof(userRepository));
		_hubContext = hubContext ?? throw new ArgumentNullException(nameof(hubContext));
		_validator = validator ?? throw new ArgumentNullException(nameof(validator));
		_mapper = mapper ?? throw new ArgumentNullException(nameof(mapper));
	}

	public async Task<MessageForCreationDto> Handle(CreateMessageCommand request, CancellationToken cancellationToken)
	{
		var validationResult = await _validator.ValidateAsync(request, cancellationToken);

		if (!validationResult.IsValid)
		{
			throw new ValidationException(validationResult.Errors);
		}

		var user = await _userRepository.GetUserByIdAsync(request.UserId);
		if (user == null)
		{
			throw new Exception("User not found.");
		}

		var messageEntity = _mapper.Map<Message>(request);
		messageEntity.Id = Guid.NewGuid();
		messageEntity.CreatedAt = DateTimeOffset.UtcNow;

		await _messageRepository.AddMessageAsync(messageEntity);

		await _messageRepository.SaveChangesAsync();

		var messageDto = _mapper.Map<MessageForCreationDto>(messageEntity);

		await _hubContext.Clients.Group(request.ChatroomId.ToString()).SendAsync(
			"ReceiveMessage",
			new MessageResponse
			{
				Text = messageEntity.Content,
				UserId = messageEntity.CreatedById,
				UserName = user.UserName,
				CreatedAt = messageEntity.CreatedAt
			});

		return messageDto;
	}
}