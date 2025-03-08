using AutoMapper;
using LLFS.LionsChat.Application.Users.Create;
using LLFS.LionsChat.Domain.Contracts;
using LLFS.LionsChat.Domain.Models;
using LLFS.LionsChat.Domain.Security;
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

    [HttpGet("{userName}")]
    public async Task<IActionResult> GetUser(string userName)
    {
        var user = await _userRepository.GetUserByUserNameAsync(userName);
        if (user == null) return NotFound();
        var userDto = _mapper.Map<UserDto>(user);
        return Ok(new ApiResponse<UserDto> { Data = userDto });
    }

    [HttpPost("register")]
    public async Task<IActionResult> Register([FromBody] UserForCreationDto userForCreationDto)
    {

        try
        {
            var createUserCommand = new CreateUserCommand(userForCreationDto.UserName, userForCreationDto.Password);
            var createdUserDto = await _mediator.Send(createUserCommand);

            return CreatedAtAction(nameof(GetUser),
            new { userName = createdUserDto.UserName },
            new ApiResponse<UserForCreationDto> { Message = "User created successfully.", Data = createdUserDto });
        }
        catch (InvalidOperationException ex)
        {
            return Conflict(new { message = ex.Message });
        }
        catch (Exception)
        {
            return StatusCode(500, new { message = "An unexpected error occurred." });
        }
    }

    [HttpPost("login")]
    public async Task<IActionResult> Login([FromBody] UserDto userDto)
    {
        var existingUser = await _userRepository.GetUserByUserNameAsync(userDto.UserName);
        if (existingUser == null)
            return NotFound(new ApiResponse<UserDto> { Message = "User not found." });

        if (!SecurityProvider.VerifyPassword(userDto.Password, existingUser.PasswordHash, existingUser.PasswordSalt))
            return BadRequest(new ApiResponse<UserDto> { Message = "Invalid credentials." });

        var token = _tokenService.GenerateToken(existingUser);
        if (string.IsNullOrEmpty(token))
        {
            return StatusCode(500, new ApiResponse<UserDto> { Message = "Token generation failed." });
        }

        var mappedUserDto = _mapper.Map<UserDto>(existingUser);  

        return Ok(new ApiResponse<LoginResponse>
        {
            Message = "Login successful.",
            Data = new LoginResponse
            {
                Token = token,
                UserDto = mappedUserDto,
                IsAdmin = existingUser.IsAdmin
            }
        });
    }


    [HttpPost("assign-admin/{userName}")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> AssignAdmin(string userName)
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (string.IsNullOrEmpty(userId) || !Guid.TryParse(userId, out Guid userGuid))
        {
            return Unauthorized(new ApiResponse<UserDto> { Message = "Invalid user." });
        }

        var currentUser = await _userRepository.GetUserByIdAsync(userGuid);
        if (currentUser == null || !currentUser.IsAdmin)
        {
            return StatusCode(StatusCodes.Status403Forbidden,
                new ApiResponse<UserDto> { Message = "Only administrators can assign admin roles." });
        }

        var user = await _userRepository.GetUserByUserNameAsync(userName);
        if (user == null)
        {
            return NotFound(new ApiResponse<UserDto> { Message = "User not found." });
        }

        user.IsAdmin = true;
        await _userRepository.UpdateUserAsync(user);

        var updatedUserDto = _mapper.Map<UserDto>(user); 

        return Ok(new ApiResponse<UserDto> { Message = "Admin role assigned successfully.", Data = updatedUserDto });
    }

    [HttpGet("search")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> SearchUsers([FromQuery] string query)
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (string.IsNullOrEmpty(userId) || !Guid.TryParse(userId, out Guid userGuid))
        {
            return Unauthorized(new ApiResponse<List<UserDto>> { Message = "Invalid user." });
        }

        var currentUser = await _userRepository.GetUserByIdAsync(userGuid);
        if (currentUser == null || !currentUser.IsAdmin)
        {
            return StatusCode(StatusCodes.Status403Forbidden,
                new ApiResponse<List<UserDto>> { Message = "Only administrators can search users." });
        }

        if (string.IsNullOrWhiteSpace(query))
        {
            return BadRequest(new ApiResponse<List<UserDto>> { Message = "Search query is required." });
        }

        var users = await _userRepository.SearchUsersAsync(query);

        var mappedUsers = _mapper.Map<List<UserDto>>(users); 

        return Ok(new ApiResponse<List<UserDto>> { Message = "Users retrieved successfully.", Data = mappedUsers });
    }

}