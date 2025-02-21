using LLFS.LionsChat.Domain.Contracts;
using LLFS.LionsChat.Domain.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Cors;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace LLFS.LionsChat.API.Controllers;

[ApiController]
[Route("api/chatrooms")]
[Authorize]
public class ChatroomController : ControllerBase
{
	private readonly IChatroomRepository _chatroomRepository;
	private readonly IUserRepository _userRepository;

	public ChatroomController(IChatroomRepository chatroomRepository, IUserRepository userRepository)
	{
		_chatroomRepository = chatroomRepository;
		_userRepository = userRepository;
	}

	[HttpGet]
    public async Task<IActionResult> GetAllChatrooms()
	{
		var chatrooms = await _chatroomRepository.GetAllChatroomsAsync();

		if (!chatrooms.Any())
		{
			return NotFound(new ApiResponse<Chatroom> { Message = "No chatrooms found." });
		}

		return Ok(new ApiResponse<List<Chatroom>> { Message = "Chatrooms retrieved successfully.", Data = chatrooms });
	}

	[HttpGet("{id}")]
	public async Task<IActionResult> GetChatroomById(Guid id)
	{
		var chatroom = await _chatroomRepository.GetChatroomByIdAsync(id);
		if (chatroom == null)
		{
			return NotFound(new ApiResponse<Chatroom> { Message = "Chatroom not found." });
		}
		return Ok(new ApiResponse<Chatroom> { Message = "Chatroom retrieved successfully.", Data = chatroom });
	}

	[HttpPost("add-chatroom")]
	[Authorize(Policy = "AdminOnly")]
	public async Task<IActionResult> AddChatroom([FromBody] Chatroom chatroom)
	{
		var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
		if (string.IsNullOrEmpty(userId) || !Guid.TryParse(userId, out Guid userGuid))
		{
			return Unauthorized(new ApiResponse<Chatroom> { Message = "Invalid user." });
		}

		var currentUser = await _userRepository.GetUserByIdAsync(userGuid);
		if (currentUser == null || !currentUser.IsAdmin)
		{
			return StatusCode(StatusCodes.Status403Forbidden,
				new ApiResponse<Chatroom> { Message = "Only administrators can create chatrooms." });
		}

		if (string.IsNullOrWhiteSpace(chatroom.Name))
		{
			return BadRequest(new ApiResponse<Chatroom> { Message = "Chatroom name is required." });
		}

		if (await _chatroomRepository.ChatroomExistsAsync(chatroom.Name))
		{
			return Conflict(new ApiResponse<Chatroom> { Message = "Chatroom already exists." });
		}

		if (chatroom.Members != null && chatroom.Members.Any())
		{
			foreach (var member in chatroom.Members)
			{
				var existingUser = await _userRepository.GetUserByUserNameAsync(member.UserName);
				if (existingUser == null)
				{
					return BadRequest(new ApiResponse<Chatroom> { Message = $"User '{member.UserName}' does not exist." });
				}
			}
		}

		await _chatroomRepository.AddChatroomAsync(chatroom);
		return CreatedAtAction(nameof(GetChatroomById), new { id = chatroom.Id },
			new ApiResponse<Chatroom> { Message = "Chatroom added successfully.", Data = chatroom });
	}

	[HttpDelete("{id}")]
	[Authorize(Roles = "Admin")]
	public async Task<IActionResult> DeleteChatroom(Guid id)
	{
		var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
		if (string.IsNullOrEmpty(userId) || !Guid.TryParse(userId, out Guid userGuid))
		{
			return Unauthorized(new ApiResponse<Chatroom> { Message = "Invalid user." });
		}

		var currentUser = await _userRepository.GetUserByIdAsync(userGuid);
		if (currentUser == null || !currentUser.IsAdmin)
		{
			return StatusCode(StatusCodes.Status403Forbidden,
				new ApiResponse<Chatroom> { Message = "Only administrators can delete chatrooms." });
		}

		var chatroom = await _chatroomRepository.GetChatroomByIdAsync(id);
		if (chatroom == null)
		{
			return NotFound(new ApiResponse<Chatroom> { Message = "Chatroom not found." });
		}

		await _chatroomRepository.DeleteChatroom(chatroom);
		return Ok(new ApiResponse<Chatroom> { Message = "Chatroom deleted successfully." });
	}
}