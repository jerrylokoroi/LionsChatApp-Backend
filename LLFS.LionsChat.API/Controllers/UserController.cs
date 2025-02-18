using LLFS.LionsChat.Domain.Contracts;
using LLFS.LionsChat.Domain.Security;
using LLFS.LionsChat.Domain.Users;
using LLFS.LionsChat.Domain.Validation;
using Microsoft.AspNetCore.Mvc;

namespace LLFS.LionsChat.API.Controllers;

[ApiController]
[Route("api/users")]
public class UserController : Controller
{
    private IUserRepository _userRepository;

    public UserController(IUserRepository userRepository)
    {
        _userRepository = userRepository;
    }

    [HttpPost("register")]
    public async Task<IActionResult> Register([FromBody] User user)
    {
        if (!RegistrationValidator.IsValidUserName(user.UserName))
            return BadRequest(new { message = "Username is required." });

        if (!RegistrationValidator.IsValidPassword(user.PasswordHash))
            return BadRequest("Password must be at least 8 characters long, include 1 number, 1 uppercase letter, and 1 special character.");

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
            return CreatedAtAction(nameof(Register), new { id = newUser.Id }, new { message = "User registered successfully." }); 
        }
        catch (InvalidOperationException ex)
        {
            return Conflict(new { message = ex.Message }); 
        }
    }

    [HttpPost("assign-admin/{userName}")]
	public async Task<IActionResult> AssignAdmin(string userName)
	{
		var user = await _userRepository.GetUserByUserNameAsync(userName);
		if (user == null)
			return NotFound("User not found.");

		if (user.IsAdmin)
			return BadRequest("User is already an admin.");

		user.IsAdmin = true;
		user.UpdatedAt = DateTimeOffset.UtcNow;

		try
		{
			await _userRepository.UpdateUserAsync(user);
			return Ok("User assigned admin role successfully.");
		}
		catch (InvalidOperationException ex)
		{
			return Conflict(ex.Message);
		}
	}

    [HttpPost("login")]
    public async Task<IActionResult> Login([FromBody] LoginRequest loginRequest)
    {
        if (!RegistrationValidator.IsValidUserName(loginRequest.UserName))
            return BadRequest(new { message = "Username must be between 3 to 40 characters." });

        if (!RegistrationValidator.IsValidPassword(loginRequest.Password))
            return BadRequest(new { message = "Password must be at least 8 characters long, include 1 number, 1 uppercase letter, and 1 special character." });

        var existingUser = await _userRepository.GetUserByUserNameAsync(loginRequest.UserName);
        if (existingUser == null)
            return NotFound(new { message = "User not found." });

        if (!SecurityProvider.VerifyPassword(loginRequest.Password, existingUser.PasswordHash, existingUser.PasswordSalt))
            return BadRequest(new { message = "Invalid credentials." });

        HttpContext.Session.SetString("UserName", existingUser.UserName);
        HttpContext.Session.SetString("UserId", existingUser.Id.ToString());
        HttpContext.Session.SetString("IsAdmin", existingUser.IsAdmin.ToString());

        return Ok(new { message = "Login successful.", user = new { existingUser.UserName, existingUser.IsAdmin } });
    }

    [HttpGet("current-user")]
    public IActionResult GetCurrentUser()
    {
        var userName = HttpContext.Session.GetString("UserName");
        var userIdString = HttpContext.Session.GetString("UserId");
        var isAdmin = HttpContext.Session.GetString("IsAdmin");

        if (string.IsNullOrEmpty(userName) || string.IsNullOrEmpty(userIdString))
            return Unauthorized(new { message = "User is not logged in." });

        Guid userId;
        if (!Guid.TryParse(userIdString, out userId))
            return Unauthorized(new { message = "Invalid user ID." });

        return Ok(new
        {
            UserName = userName,
            UserId = userId,
            IsAdmin = bool.Parse(isAdmin ?? "false")
        });
    }
    [HttpPost("logout")]
public IActionResult Logout()
{
    HttpContext.Session.Clear();
    return Ok(new { message = "Logged out successfully." });
}

}