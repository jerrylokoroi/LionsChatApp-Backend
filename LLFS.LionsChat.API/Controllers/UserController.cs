using AutoMapper;
using LLFS.LionsChat.Application.Users.Create;
using LLFS.LionsChat.Application.Users.Get;
using LLFS.LionsChat.Application.Users.Update;
using LLFS.LionsChat.Domain.Contracts;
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
        var query = new GetUserByUserNameQuery(userName);
        var userDto = await _mediator.Send(query);

        if (userDto == null) return NotFound(new ApiResponse<UserDto> { Message = "User not found." });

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
        var result = await _mediator.Send(new UpdateUserRoleCommand(userName, true));

        if (!result)
            return NotFound(new ApiResponse<UserDto> { Message = "User not found or update failed." });

        return Ok(new ApiResponse<UserDto> { Message = "Admin role assigned successfully." });
    }

    [HttpGet("search")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> SearchUsers([FromQuery] string UserName)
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

        if (string.IsNullOrWhiteSpace(UserName))
        {
            return BadRequest(new ApiResponse<List<UserDto>> { Message = "Search UserName is required." });
        }

        var user = await _mediator.Send(new GetUserByUserNameQuery(UserName));

        if (user == null)
            return NotFound(new ApiResponse<UserDto> { Message = "User not found." });

        return Ok(new ApiResponse<UserDto> { Message = "Users retrieved successfully.", Data = user });
    }
}