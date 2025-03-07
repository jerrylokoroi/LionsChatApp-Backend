using AutoMapper;
using LLFS.LionsChat.Application.Users.Create;
using LLFS.LionsChat.Domain.Contracts;
using LLFS.LionsChat.Domain.Models;
using LLFS.LionsChat.Domain.Security;
using LLFS.LionsChat.Domain.Validation;
using LLFS.LionsChatApp.Application.Response;
using LLFS.LionsChatApp.Application.Users.Create;
using LLFS.LionsChatApp.Application.Users.Get;
using MediatR;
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
    private readonly IMapper _mapper;
	private readonly IMediator _mediator;

    public UserController(IUserRepository userRepository, ITokenService tokenService, IMapper mapper, IMediator mediator)
    {
        _userRepository = userRepository;
        _tokenService = tokenService;
        _mapper = mapper;
		_mediator = mediator;	
    }

    [HttpPost("register")]
    public async Task<IActionResult> Register([FromBody] UserForCreationDto userForCreationDto)
    {
		//if (string.IsNullOrWhiteSpace(userForCreationDto.UserName) || string.IsNullOrWhiteSpace(userForCreationDto.Password))
		//	return BadRequest(new ApiResponse<UserForCreationDto> { Message = "Username and password are required." });

		//if (!RegistrationValidator.IsValidUserName(userForCreationDto.UserName))
  //          return BadRequest(new ApiResponse<UserForCreationDto> { Message = "Username is required." });

  //      if (!RegistrationValidator.IsValidPassword(userForCreationDto.Password))
  //          return BadRequest(new ApiResponse<UserForCreationDto> { Message = "Password must be at least 8 characters long, include 1 number, 1 uppercase letter, and 1 special character." });

		//if (await _userRepository.UserExistsAsync(userForCreationDto.UserName))
		//	return Conflict(new ApiResponse<UserForCreationDto> { Message = "User already exists." });

		//string hashedPassword = SecurityProvider.HashPassword(userForCreationDto.Password, out string salt);

		//var userEntity = _mapper.Map<User>(userForCreationDto);
  //      userEntity.PasswordHash = hashedPassword;
  //      userEntity.PasswordSalt = salt;

  //      try
  //      {
  //          var createdUserDto = _mapper.Map<UserForCreationDto>(userEntity);
  //          await _userRepository.AddUserAsync(userEntity);
  //          return CreatedAtAction(nameof(Register), new { id = userEntity.Id }, new ApiResponse<UserForCreationDto> { Message = "User registered successfully.", Data = createdUserDto }); 
  //      }
  //      catch (InvalidOperationException ex)
  //      {
		//	return Conflict(new { message = ex.Message });
		//}

        var createUserCommand = new CreateUserCommand(userForCreationDto);
		_mediator.Send(createUserCommand);

        return Ok(createUserCommand);
    }

  //  [HttpPost("login")]
  //  public async Task<IActionResult> Login([FromBody] UserDto userDto)
  //  {
  //      var existingUser = await _userRepository.GetUserByUserNameAsync(userDto.UserName);
  //      if (existingUser == null)
  //          return NotFound(new ApiResponse<UserForCreationDto> { Message = "User not found." });

  //      if (!SecurityProvider.VerifyPassword(userDto.Password, existingUser.PasswordHash, existingUser.PasswordSalt))
  //          return BadRequest(new ApiResponse<UserForCreationDto> { Message = "Invalid credentials." });

		//var token = _tokenService.GenerateToken(existingUser);
  //      if (string.IsNullOrEmpty(token))
  //      {
  //          return StatusCode(500, new ApiResponse<UserForCreationDto> { Message = "Token generation failed." });
  //      }

  //      var userDto = _mapper.Map<UserDto>(existingUser);
  //      return Ok(new ApiResponse<LoginResponse>
		//{
		//	Message = "Login successful.",
		//	Data = new LoginResponse
		//	{
		//		Token = token,
  //              UserDto = userDto,
		//		IsAdmin = existingUser.IsAdmin
		//	}
		//});
  //  }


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