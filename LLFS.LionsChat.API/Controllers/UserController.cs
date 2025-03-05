using LLFS.LionsChat.Domain.Contracts;
using LLFS.LionsChat.Domain.Models;
using LLFS.LionsChat.Domain.Response;
using LLFS.LionsChat.Domain.Security;
using LLFS.LionsChat.Domain.Users;
using LLFS.LionsChat.Domain.Validation;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace LLFS.LionsChat.API.Controllers;

[ApiController]
[Route("api/users")]
public class UserController : Controller
{
    private IUserRepository _userRepository;
	private readonly ITokenService _tokenService;

	public UserController(IUserRepository userRepository, ITokenService tokenService)
	{
		_userRepository = userRepository;
		_tokenService = tokenService;
	}

	[HttpPost("register")]
    public async Task<IActionResult> Register([FromBody] User user)
    {
		if (string.IsNullOrWhiteSpace(user.UserName) || string.IsNullOrWhiteSpace(user.PasswordHash))
			return BadRequest(new ApiResponse<User> { Message = "Username and password are required." });

		if (!RegistrationValidator.IsValidUserName(user.UserName))
            return BadRequest(new ApiResponse<User> { Message = "Username is required." });

        if (!RegistrationValidator.IsValidPassword(user.PasswordHash))
            return BadRequest(new ApiResponse<User> { Message = "Password must be at least 8 characters long, include 1 number, 1 uppercase letter, and 1 special character." });

		if (await _userRepository.UserExistsAsync(user.UserName))
			return Conflict(new ApiResponse<User> { Message = "User already exists." });

		string hashedPassword = SecurityProvider.HashPassword(user.PasswordHash, out string salt);

        var newUser = new User
        {
            UserName = user.UserName,
            PasswordHash = hashedPassword,
            PasswordSalt = salt,
            IsAdmin = false,
            CreatedAt = DateTimeOffset.UtcNow,
            UpdatedAt = DateTimeOffset.UtcNow
        };

        try
        {
            await _userRepository.AddUserAsync(newUser);
            return CreatedAtAction(nameof(Register), new { id = newUser.Id }, new ApiResponse<User> { Message = "User registered successfully.", Data = newUser }); 
        }
        catch (InvalidOperationException ex)
        {
			return Conflict(new { message = ex.Message });
		}
    }

    [HttpPost("assign-admin/{userName}")]
	[Authorize(Roles = "Admin")]
	public async Task<IActionResult> AssignAdmin(string userName)
	{
		var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
		if (string.IsNullOrEmpty(userId) || !Guid.TryParse(userId, out Guid userGuid))
		{
			return Unauthorized(new ApiResponse<User> { Message = "Invalid user." });
		}

		var currentUser = await _userRepository.GetUserByIdAsync(userGuid);
		if (currentUser == null || !currentUser.IsAdmin)
		{
			return StatusCode(StatusCodes.Status403Forbidden,
				new ApiResponse<User> { Message = "Only administrators can assign admin roles." });
		}

		var user = await _userRepository.GetUserByUserNameAsync(userName);
		if (user == null)
		{
			return NotFound(new ApiResponse<User> { Message = "User not found." });
		}

		user.IsAdmin = true;
		await _userRepository.UpdateUserAsync(user);
		return Ok(new ApiResponse<User> { Message = "Admin role assigned successfully.", Data = user });
	}

    [HttpPost("login")]
    public async Task<IActionResult> Login([FromBody] LoginRequest loginRequest)
    {
        if (!RegistrationValidator.IsValidUserName(loginRequest.UserName))
            return BadRequest(new ApiResponse<User> { Message = "Username must be between 3 to 40 characters." });

        if (!RegistrationValidator.IsValidPassword(loginRequest.Password))
            return BadRequest(new ApiResponse<User> { Message = "Password must be at least 8 characters long, include 1 number, 1 uppercase letter, and 1 special character." });

        var existingUser = await _userRepository.GetUserByUserNameAsync(loginRequest.UserName);
        if (existingUser == null)
            return NotFound(new ApiResponse<User> { Message = "User not found." });

        if (!SecurityProvider.VerifyPassword(loginRequest.Password, existingUser.PasswordHash, existingUser.PasswordSalt))
            return BadRequest(new ApiResponse<User> { Message = "Invalid credentials." });

		var token = _tokenService.GenerateToken(existingUser);
        if (string.IsNullOrEmpty(token))
        {
            return StatusCode(500, new ApiResponse<User> { Message = "Token generation failed." });
        }

        return Ok(new ApiResponse<LoginResponse>
		{
			Message = "Login successful.",
			Data = new LoginResponse
			{
				Token = token,
				User = existingUser,
				IsAdmin = existingUser.IsAdmin
			}
		});
    }

	[HttpGet("search")]
	[Authorize(Roles = "Admin")]
	public async Task<IActionResult> SearchUsers([FromQuery] string query)
	{
		var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
		if (string.IsNullOrEmpty(userId) || !Guid.TryParse(userId, out Guid userGuid))
		{
			return Unauthorized(new ApiResponse<List<User>> { Message = "Invalid user." });
		}

		var currentUser = await _userRepository.GetUserByIdAsync(userGuid);
		if (currentUser == null || !currentUser.IsAdmin)
		{
			return StatusCode(StatusCodes.Status403Forbidden,
				new ApiResponse<List<User>> { Message = "Only administrators can search users." });
		}

		if (string.IsNullOrWhiteSpace(query))
		{
			return BadRequest(new ApiResponse<List<User>> { Message = "Search query is required." });
		}

		var users = await _userRepository.SearchUsersAsync(query);
		return Ok(new ApiResponse<List<User>> { Message = "Users retrieved successfully.", Data = users });
	}
}