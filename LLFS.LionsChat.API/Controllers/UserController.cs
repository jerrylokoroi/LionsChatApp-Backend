using AutoMapper;
using LLFS.LionsChat.Application.Users.Create;
using LLFS.LionsChat.Application.Users.Get;
using LLFS.LionsChat.Application.Users.Services;
using LLFS.LionsChat.Application.Users.Update;
using LLFS.LionsChat.Domain.Contracts;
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
        try
        {
            var getUserByUserNameQuery = new GetUserByUserNameQuery(userName);
            var userDto = await _mediator.Send(getUserByUserNameQuery);

            if (userDto == null) return NotFound(new ApiResponse<UserDto> { Message = "User not found." });
            return Ok(new ApiResponse<UserDto>
            {
                Data = userDto,
                Message = "User retrieved successfully."
            });
        }
        catch (Exception ex)
        {

            return StatusCode(500, new { message = "An error occurred.", details = ex.Message });
        }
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
        try
        {
            var loginUserCommand = new LoginCommand(userDto.UserName, userDto.Password);
            var loginResponse = await _mediator.Send(loginUserCommand);

            if (loginUserCommand == null)
                return BadRequest(new ApiResponse<UserDto> { Message = "Invalid credentials." });

            return Ok(new ApiResponse<LoginResponse>
            {
                Message = "Login successful.",
                Data = loginResponse
            });
        }
        catch (Exception ex)
        {

            return StatusCode(500, new { message = "An error occurred during login.", details = ex.Message });

        }
    }


    [HttpPost("assign-admin/{userName}")]
    [Authorize(Roles = "User")]
    public async Task<IActionResult> AssignAdmin(string userName)
    {

        try
        {
            var currentUserId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (string.IsNullOrEmpty(currentUserId) || !Guid.TryParse(currentUserId, out Guid userGuid))
                return Unauthorized(new ApiResponse<UserDto> { Message = "Invalid user." });

            var currentUser = await _userRepository.GetUserByIdAsync(userGuid);
            if (currentUser == null || !currentUser.IsAdmin)
            {
                return StatusCode(403, new ApiResponse<UserDto> { Message = "Only administrators can assign admin roles." });
            }

            var result = await _mediator.Send(new UpdateUserRoleCommand(userName, true));
            if (!result)
                return NotFound(new ApiResponse<UserDto> { Message = "User not found or update failed." });

            return Ok(new ApiResponse<UserDto> { Message = "Admin role assigned successfully." });
        }
        catch (Exception ex)
        {
            return StatusCode(500, new { message = "An error occurred.", details = ex.Message });
        }
    }

    [HttpGet("search")]
    [Authorize(Roles = "User")]
    public async Task<IActionResult> SearchUsers([FromQuery] string userName)
    {
        try
        {
            var currentUserId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (string.IsNullOrEmpty(currentUserId) || !Guid.TryParse(currentUserId, out Guid userGuid))
                return Unauthorized(new ApiResponse<List<UserDto>> { Message = "Invalid user." });

            var currentUser = await _userRepository.GetUserByIdAsync(userGuid);
            if (currentUser == null || !currentUser.IsAdmin)
            {
                return StatusCode(403, new ApiResponse<List<UserDto>> { Message = "Only administrators can search users." });
            }

            if (string.IsNullOrWhiteSpace(userName))
                return BadRequest(new ApiResponse<List<UserDto>> { Message = "Search userName is required." });

            var user = await _mediator.Send(new GetUserByUserNameQuery(userName));
            if (user == null)
                return NotFound(new ApiResponse<UserDto> { Message = "User not found." });

            return Ok(new ApiResponse<UserDto> { Message = "User retrieved successfully.", Data = user });
        }
        catch (Exception ex)
        {
            return StatusCode(500, new { message = "An error occurred.", details = ex.Message });
        }
    }
}