using LLFS.LionsChat.API.Controllers;
using LLFS.LionsChat.Domain.Contracts;
using LLFS.LionsChat.Domain.Users;
using Microsoft.AspNetCore.Mvc;
using Moq;
using Xunit;

namespace LLFS.LionsChat.API.Tests.Controllers;

public class UserControllerTests
{
	private readonly Mock<IUserRepository> _userRepositoryMock;
	private readonly UserController _userController;

	public UserControllerTests()
	{
		_userRepositoryMock = new Mock<IUserRepository>();
		_userController = new UserController(_userRepositoryMock.Object);
	}

	[Theory]
	[InlineData(null, "password")]
	[InlineData("username", null)]
	[InlineData("", "password")]
	[InlineData("username", "")]
	public async Task Register_ReturnsBadRequest_WhenUserNameOrPasswordIsMissing(string username, string password)
	{
		// Arrange
		var user = new User { UserName = username, PasswordHash = password };

		// Act
		var result = await _userController.Register(user);

		// Assert
		var badRequestResult = Assert.IsType<BadRequestObjectResult>(result);
		Assert.Equal("Username and password are required.", badRequestResult.Value);
		_userRepositoryMock.Verify(r => r.AddUserAsync(It.IsAny<User>()), Times.Never);
	}

	[Fact]
	public async Task Register_ReturnsCreated_WhenRegistrationIsSuccessful()
	{
		// Arrange
		var user = new User { UserName = "testuser", PasswordHash = "Testpass@123" };

		User registeredUser = null;
		_userRepositoryMock.Setup(r => r.AddUserAsync(It.IsAny<User>()))
			.Callback<User>(u => registeredUser = u)
			.Returns(Task.CompletedTask);

		// Act
		var result = await _userController.Register(user);

		// Assert
		var createdAtResult = Assert.IsType<CreatedAtActionResult>(result);
		var resultValue = createdAtResult.Value as ApiResponse;

		Assert.NotNull(resultValue);
		Assert.Equal("User registered successfully.", resultValue.Message);

		Assert.NotNull(registeredUser);
		Assert.Equal(user.UserName, registeredUser.UserName);
		Assert.NotEqual(user.PasswordHash, registeredUser.PasswordHash);
		Assert.False(registeredUser.IsAdmin);
		Assert.NotEqual(default, registeredUser.CreatedAt);
		Assert.NotEqual(default, registeredUser.UpdatedAt);
	}

	[Fact]
	public async Task Register_ReturnsConflict_WhenUserAlreadyExists()
	{
		// Arrange
		var existingUser = new User { UserName = "existinguser", PasswordHash = "Testpass@123" };
		_userRepositoryMock.Setup(r => r.UserExistsAsync(existingUser.UserName))
			.ReturnsAsync(true);

		// Act
		var result = await _userController.Register(existingUser);

		// Assert
		var conflictResult = Assert.IsType<ConflictObjectResult>(result);
		var resultValue = conflictResult.Value as ApiResponse;

		Assert.NotNull(resultValue);
		Assert.Equal("User already exists.", resultValue.Message);
	}

	[Fact]
	public async Task AssignAdmin_ReturnsNotFound_WhenUserDoesNotExist()
	{
		// Arrange
		var userName = "boni";

		_userRepositoryMock.Setup(r => r.GetUserByUserNameAsync(userName))
			.ReturnsAsync((User)null);

		// Act
		var result = await _userController.AssignAdmin(userName);

		// Assert
		var notFoundResult = Assert.IsType<NotFoundObjectResult>(result);
		Assert.Equal("User not found.", notFoundResult.Value);
	}

	[Fact]
	public async Task AssignAdmin_ReturnsBadRequest_WhenUserAlreadyAdmin()
	{
		// Arrange
		var userName = "adminuser";
		var existingUser = new User { UserName = userName, IsAdmin = true };

		_userRepositoryMock.Setup(r => r.GetUserByUserNameAsync(userName))
			.ReturnsAsync(existingUser);

		// Act
		var result = await _userController.AssignAdmin(userName);

		// Assert
		var badRequestResult = Assert.IsType<BadRequestObjectResult>(result);
		Assert.Equal("User is already an admin.", badRequestResult.Value);
		_userRepositoryMock.Verify(r => r.UpdateUserAsync(It.IsAny<User>()), Times.Never);
	}

	[Fact]
	public async Task AssignAdmin_ReturnsOk_WhenAdminAssignedSuccessfully()
	{
		// Arrange
		var userName = "testuser";
		var originalUpdatedAt = DateTimeOffset.UtcNow.AddDays(-1);
		var existingUser = new User
		{
			UserName = userName,
			IsAdmin = false,
			UpdatedAt = originalUpdatedAt
		};

		User updatedUser = null;
		_userRepositoryMock.Setup(r => r.GetUserByUserNameAsync(userName))
			.ReturnsAsync(existingUser);
		_userRepositoryMock.Setup(r => r.UpdateUserAsync(It.IsAny<User>()))
			.Callback<User>(u => updatedUser = u)
			.Returns(Task.CompletedTask);

		// Act
		var result = await _userController.AssignAdmin(userName);

		// Assert
		var okResult = Assert.IsType<OkObjectResult>(result);
		Assert.Equal("User assigned admin role successfully.", okResult.Value);

		Assert.NotNull(updatedUser);
		Assert.True(updatedUser.IsAdmin);
		Assert.True(updatedUser.UpdatedAt > originalUpdatedAt);
	}
}