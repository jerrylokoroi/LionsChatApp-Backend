using LLFS.LionsChat.Domain.Contracts;
using LLFS.LionsChat.Domain.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.SignalR;
using System.Security.Claims;
using LLFS.LionsChatApp.Application.Response;
using MediatR;
using LLFS.LionsChat.Application.Chatrooms.Get;
using LLFS.LionsChat.Application.Chatrooms.Create;
using LLFS.LionsChat.Application.Hubs;
using LLFS.LionsChat.Application.Chatrooms.Delete;
using LLFS.LionsChat.Application.Chatrooms.Profiles;
using FluentValidation;

namespace LLFS.LionsChat.API.Controllers;

[ApiController]
[Route("api/chatrooms")]
[Authorize]
public class ChatroomController : ControllerBase
{
	private readonly IChatroomRepository _chatroomRepository;
	private readonly IUserRepository _userRepository;
	private readonly IMessageRepository _messageRepository;
	private readonly IHubContext<LionsChatHub> _hubContext;
	private readonly IMediator _mediator;
	private readonly IValidator<ChatroomForCreationDto> _chatroomValidator;

    public ChatroomController(IChatroomRepository chatroomRepository, IUserRepository userRepository, IMessageRepository messageRepository, IHubContext<LionsChatHub> hubContext, IMediator mediator, IValidator<ChatroomForCreationDto> validator)
	{
		_chatroomRepository = chatroomRepository ?? throw new ArgumentNullException(nameof(chatroomRepository));
		_userRepository = userRepository ?? throw new ArgumentNullException(nameof(userRepository));
		_messageRepository = messageRepository ?? throw new ArgumentNullException(nameof(messageRepository));
		_hubContext = hubContext ?? throw new ArgumentNullException(nameof(hubContext));
        _mediator = mediator ?? throw new ArgumentNullException(nameof(mediator));
        _chatroomValidator = validator ?? throw new ArgumentNullException(nameof(validator));
    }

	[HttpGet]
    public async Task<IActionResult> GetAllChatrooms()
	{
		try
		{
            var chatrooms = await _mediator.Send(new GetAllChatroomsQuery());
            if (!chatrooms.Any())
            {
                return NotFound(new ApiResponse<Chatroom> { Message = "No chatrooms found." });
            }

            return Ok(new ApiResponse<List<ChatroomDto>> { Message = "Chatrooms retrieved successfully.", Data = chatrooms });
        }
        catch (Exception ex)
		{
            return StatusCode(500, new ApiResponse<string> { Message = "Internal server error", Data = ex.Message });
        }
    }

	[HttpGet("{id}")]
	public async Task<IActionResult> GetChatroomById(Guid id)
	{
		try
		{
            var chatroom = await _mediator.Send(new GetChatroomByIdQuery { Id = id }); if (chatroom == null)
            {
                return NotFound(new ApiResponse<Chatroom> { Message = "Chatroom not found." });
            }
            return Ok(new ApiResponse<ChatroomDto> { Message = "Chatroom retrieved successfully.", Data = chatroom });
        }
        catch (Exception ex)
        {
            return StatusCode(500, new ApiResponse<string> { Message = "Internal server error", Data = ex.Message });
        }
    }

    [HttpPost("add-chatroom")]
    [Authorize(Policy = "AdminOnly")]
    public async Task<IActionResult> AddChatroom([FromBody] ChatroomForCreationDto chatroomDto)
    {
        try
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (string.IsNullOrEmpty(userId) || !Guid.TryParse(userId, out Guid userGuid))
            {
                return Unauthorized(new ApiResponse<ChatroomForCreationDto> { Message = "Invalid user." });
            }

            var currentUser = await _userRepository.GetUserByIdAsync(userGuid);
            if (currentUser == null || !currentUser.IsAdmin)
            {
                return StatusCode(StatusCodes.Status403Forbidden,
                    new ApiResponse<ChatroomForCreationDto> { Message = "Only administrators can create chatrooms." });
            }

            var command = new CreateChatroomCommand
            {
                Name = chatroomDto.Name,
                MemberUserNames = chatroomDto.Members?.Select(m => m.UserName).ToList()
            };

            var chatroom = await _mediator.Send(command);

            var chatroomDtoResponse = new ChatroomDto
            {
                Id = chatroom.Id,
                Name = chatroom.Name,
                Members = chatroom.Members.Select(m => m.UserName).ToList()
            };

            return CreatedAtAction(nameof(GetChatroomById), new { id = chatroom.Id },
                new ApiResponse<ChatroomDto> { Message = "Chatroom added successfully.", Data = chatroomDtoResponse });
        }
        catch (ValidationException ex)
        {
            return BadRequest(new ApiResponse<ChatroomForCreationDto>
            {
                Message = "Validation failed.",
                Data = chatroomDto,
                Errors = ex.Errors.Select(e => e.ErrorMessage).ToList()
            });
        }
        catch (Exception ex)
        {
            return StatusCode(500, new ApiResponse<string> { Message = "Internal server error", Data = ex.Message });
        }
    }


    [HttpDelete("{id}")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> DeleteChatroom(Guid id)
    {
		try
		{
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (string.IsNullOrEmpty(userId) || !Guid.TryParse(userId, out Guid userGuid))
                return Unauthorized(new ApiResponse<Chatroom> { Message = "Invalid user." });

            var currentUser = await _userRepository.GetUserByIdAsync(userGuid);
            if (currentUser == null || !currentUser.IsAdmin)
                return StatusCode(StatusCodes.Status403Forbidden,
                    new ApiResponse<Chatroom> { Message = "Only administrators can delete chatrooms." });

            await _mediator.Send(new DeleteChatroomCommand { Id = id });
            return Ok(new ApiResponse<Chatroom> { Message = "Chatroom deleted successfully." });
        }
        catch (Exception ex)
        {
            return StatusCode(500, new ApiResponse<string> { Message = "Internal server error", Data = ex.Message });
        }
    }

    [HttpGet("{id}/messages")]
	public async Task<IActionResult> GetMessagesByChatroomId(Guid id)
	{
		var messages = await _messageRepository.GetMessagesByChatroomIdAsync(id);
		if (messages == null || !messages.Any())
		{
			return Ok(new ApiResponse<List<MessageResponse>> { Message = "No messages found.", Data = [] });
		}
		return Ok(new ApiResponse<List<Message>> { Message = "Messages retrieved successfully.", Data = messages });
	}

	[HttpPost("{id}/messages")]
	public async Task<IActionResult> AddMessageToChatroom(Guid id, [FromBody] MessageResponse messageRequest)
	{
		Console.WriteLine($"Received request for chatroom {id}, user {messageRequest.UserId}");
		var chatroom = await _chatroomRepository.GetChatroomByIdAsync(id);
		if (chatroom == null)
		{
			Console.WriteLine("Chatroom not found");
			return NotFound(new ApiResponse<string> { Message = "Chatroom not found." });
		}
		Console.WriteLine("Chatroom found");

		try
		{
			var user = await _userRepository.GetUserByIdAsync(messageRequest.UserId);
			if (user == null)
			{
				Console.WriteLine("User not found");
				return BadRequest(new ApiResponse<string> { Message = "User not found." });
			}
			Console.WriteLine("User found");

			var messageEntity = new Message
			{
				Id = Guid.NewGuid(),
				ChatroomId = id,
				Content = messageRequest.Text,
				CreatedById = messageRequest.UserId,
				CreatedAt = DateTimeOffset.UtcNow
			};
			Console.WriteLine("Message entity created");

			await _messageRepository.AddMessageAsync(messageEntity);
			Console.WriteLine("Message saved to database");

			var messageResponse = new MessageResponse
			{
				UserId = messageEntity.CreatedById,
				Text = messageEntity.Content,
				UserName = user.UserName,
				CreatedAt = messageEntity.CreatedAt
			};
			Console.WriteLine($"Broadcasting to group {id}");
			await _hubContext.Clients.Group(id.ToString()).SendAsync("ReceiveMessage", messageResponse);
			Console.WriteLine("Message broadcasted");

			var messageDto = new MessageDto
			{
				Id = messageEntity.Id,
				ChatroomId = messageEntity.ChatroomId,
				Content = messageEntity.Content,
				CreatedAt = messageEntity.CreatedAt,
				CreatedById = messageEntity.CreatedById,
				UserName = user.UserName
			};

			return Ok(new ApiResponse<MessageDto> { Message = "Message added successfully.", Data = messageDto });
		}
		catch (Exception ex)
		{
			Console.WriteLine($"Error: {ex.Message}");
			Console.WriteLine($"Stack trace: {ex.StackTrace}");
			return StatusCode(500, new ApiResponse<string> { Message = "Internal server error", Data = ex.Message });
		}
	}
}