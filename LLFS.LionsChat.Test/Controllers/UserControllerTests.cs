//using AutoMapper;
//using LLFS.LionsChat.API.Controllers;
//using LLFS.LionsChat.Domain.Contracts;
//using LLFS.LionsChat.Domain.Models;
//using LLFS.LionsChat.Domain.Security;
//using LLFS.LionsChatApp.Application.Response;
//using LLFS.LionsChatApp.Application.Users.Create;
//using LLFS.LionsChatApp.Application.Users.Get;
//using LLFS.LionsChatApp.Application.Users.Profiles;
//using Microsoft.AspNetCore.Mvc;
//using Moq;

//namespace LLFS.LionsChat.API.Tests.Controllers;

//public class UserControllerTests
//{
//	private readonly Mock<IUserRepository> _userRepositoryMock;
//	private readonly Mock<ITokenService> _tokenServiceMock;
//	private readonly UserController _userController;
//	private readonly IMapper _mapper;

//	public UserControllerTests()
//	{
//		var config = new MapperConfiguration(cfg => cfg.AddProfile<UserForCreationDtoToUserProfile>());
//        _mapper = config.CreateMapper();
//        _userRepositoryMock = new Mock<IUserRepository>();
//		_tokenServiceMock = new Mock<ITokenService>();
//        _userController = new UserController(_userRepositoryMock.Object, _tokenServiceMock.Object, _mapper);
//	}

//	[Theory]
//	[InlineData(null, "password")]
//	[InlineData("username", null)]
//	[InlineData("", "password")]
//	[InlineData("username", "")]
//	public async Task Register_ReturnsBadRequest_WhenUserNameOrPasswordIsMissing(string username, string password)
//	{
//		// Arrange
//		var userForCreationDto = new UserForCreationDto { UserName = username, Password = password };

//		// Act
//		var result = await _userController.Register(userForCreationDto);

//		// Assert
//		var badRequestResult = Assert.IsType<BadRequestObjectResult>(result);
//		var resultValue = badRequestResult.Value as ApiResponse<User>;

//		Assert.NotNull(resultValue);
//		Assert.Equal("Username and password are required.", resultValue.Message);
//		_userRepositoryMock.Verify(r => r.AddUserAsync(It.IsAny<User>()), Times.Never);
//	}

//	[Fact]
//	public async Task Register_ReturnsCreated_WhenRegistrationIsSuccessful()
//	{
//		// Arrange
//		var userForCreationDto = new UserForCreationDto { UserName = "testuser", Password = "Testpass@123" };

//		UserDto registeredUser = null;
//		_userRepositoryMock.Setup(r => r.AddUserAsync(It.IsAny<User>()))
//			.Callback<UserDto>(u => registeredUser = u)
//			.Returns(Task.CompletedTask);

//		// Act
//		var result = await _userController.Register(userForCreationDto);

//		// Assert
//		var createdAtResult = Assert.IsType<CreatedAtActionResult>(result);
//		var resultValue = createdAtResult.Value as ApiResponse<UserForCreationDto>;

//		Assert.NotNull(resultValue);
//		Assert.Equal("User registered successfully.", resultValue.Message);

//		Assert.NotNull(registeredUser);
//		Assert.Equal(userForCreationDto.UserName, registeredUser.UserName);
//		Assert.NotEqual(userForCreationDto.Password, registeredUser.Password);
//		Assert.False(registeredUser.IsAdmin);
//		//Assert.NotEqual(default, registeredUser.CreatedAt);
//		//Assert.NotEqual(default, registeredUser.UpdatedAt);
//	}

//	[Fact]
//	public async Task Register_ReturnsConflict_WhenUserAlreadyExists()
//	{
//		// Arrange
//		var existingUserForCreationDto = new UserForCreationDto { UserName = "existinguser", Password = "Testpass@123" };
//		_userRepositoryMock.Setup(r => r.UserExistsAsync(existingUserForCreationDto.UserName))
//			.ReturnsAsync(true);

//		// Act
//		var result = await _userController.Register(existingUserForCreationDto);

//		// Assert
//		var conflictResult = Assert.IsType<ConflictObjectResult>(result);
//		var resultValue = conflictResult.Value as ApiResponse<User>;

//		Assert.NotNull(resultValue);
//		Assert.Equal("User already exists.", resultValue.Message);
//	}

//	[Fact]
//	public async Task AssignAdmin_ReturnsNotFound_WhenUserDoesNotExist()
//	{
//		// Arrange
//		var userName = "boni";

//		_userRepositoryMock.Setup(r => r.GetUserByUserNameAsync(userName))
//			.ReturnsAsync((User)null);

//		// Act
//		var result = await _userController.AssignAdmin(userName);

//		// Assert
//		var notFoundResult = Assert.IsType<NotFoundObjectResult>(result);
//		var notFoundValue = notFoundResult.Value as ApiResponse<User>;

//		Assert.NotNull(notFoundValue);
//		Assert.Equal("User not found.", notFoundValue.Message);
//	}

//	[Fact]
//	public async Task AssignAdmin_ReturnsBadRequest_WhenUserAlreadyAdmin()
//	{
//		// Arrange
//		var userName = "adminuser";
//		var existingUser = new User { UserName = userName, IsAdmin = true };

//		_userRepositoryMock.Setup(r => r.GetUserByUserNameAsync(userName))
//			.ReturnsAsync(existingUser);

//		// Act
//		var result = await _userController.AssignAdmin(userName);

//		// Assert
//		var badRequestResult = Assert.IsType<BadRequestObjectResult>(result);
//		var resultValue = badRequestResult.Value as ApiResponse<User>;
//		Assert.NotNull(resultValue);
//		Assert.Equal("User is already an admin.", resultValue.Message);
//		_userRepositoryMock.Verify(r => r.UpdateUserAsync(It.IsAny<User>()), Times.Never);
//	}

//	[Fact]
//	public async Task AssignAdmin_ReturnsOk_WhenAdminAssignedSuccessfully()
//	{
//		// Arrange
//		var userName = "testuser";
//		var originalUpdatedAt = DateTimeOffset.UtcNow.AddDays(-1);
//		var existingUser = new User
//		{
//			UserName = userName,
//			IsAdmin = false,
//			UpdatedAt = originalUpdatedAt
//		};

//		User updatedUser = null;
//		_userRepositoryMock.Setup(r => r.GetUserByUserNameAsync(userName))
//			.ReturnsAsync(existingUser);
//		_userRepositoryMock.Setup(r => r.UpdateUserAsync(It.IsAny<User>()))
//			.Callback<User>(u => updatedUser = u)
//			.Returns(Task.CompletedTask);

//		// Act
//		var result = await _userController.AssignAdmin(userName);

//		// Assert
//		var okResult = Assert.IsType<OkObjectResult>(result);
//		var okValue = okResult.Value as ApiResponse<User>;

//		Assert.NotNull(okValue);
//		Assert.Equal("User assigned admin role successfully.", okValue.Message);
//		Assert.True(updatedUser.IsAdmin);
//		Assert.True(updatedUser.UpdatedAt > originalUpdatedAt);
//	}

//    [Fact]
//    public async Task Login_ReturnsBadRequest_WhenUserNameIsInvalid()
//    {
//        // Arrange
//        var userForCreationDto = new UserForCreationDto { UserName = "a", Password = "ValidPass123!" };

//        // Act
//        var result = await _userController.Login(userForCreationDto);

//        // Assert
//        var badRequestResult = Assert.IsType<BadRequestObjectResult>(result);
//        var response = Assert.IsType<ApiResponse<User>>(badRequestResult.Value);

//        Assert.Equal("Username must be between 3 to 40 characters.", response.Message);
//    }


//    [Fact]
//    public async Task Login_ReturnsBadRequest_WhenPasswordIsInvalid()
//    {
//        // Arrange
//        var userForCreationDto = new UserForCreationDto { UserName = "ValidUser", Password = "Short" };

//        // Act
//        var result = await _userController.Login(userForCreationDto);

//        // Assert
//        var badRequestResult = Assert.IsType<BadRequestObjectResult>(result);
//        var response = Assert.IsType<ApiResponse<User>>(badRequestResult.Value);

//        Assert.Equal("Password must be at least 8 characters long, include 1 number, 1 uppercase letter, and 1 special character.", response.Message);
//    }


//    [Fact]
//    public async Task Login_ReturnsNotFound_WhenUserDoesNotExist()
//    {
//        //Arrange
//        var userForCreationDto = new UserForCreationDto { UserName = "NonExistentUser", Password = "ValidPass123!" };

//        _userRepositoryMock.Setup(repo => repo.GetUserByUserNameAsync(userForCreationDto.UserName))
//                           .ReturnsAsync((User)null);

//        //Act
//        var result = await _userController.Login(userForCreationDto);

//        //Assert
//        Assert.IsType<NotFoundObjectResult>(result);
//    }

//    [Fact]
//    public async Task Login_ReturnsBadRequest_WhenPasswordIsIncorrect()
//    {
//        //Arrange
//        var userForCreationDto = new UserForCreationDto { UserName = "ValidUser", Password = "WrongPass123!" };
//        var existingUser = new User
//        {
//            UserName = "ValidUser",
//            PasswordHash = "A3F56B4E8D9C2F1A3B4C5D6E7F8A9B0C",
//            PasswordSalt = "4F2A6D3C8E9B1A0D2C4F6E7A5B9C8D0F"
//        };

//        _userRepositoryMock.Setup(repo => repo.GetUserByUserNameAsync(userForCreationDto.UserName))
//                           .ReturnsAsync(existingUser);

//        bool isPasswordValid = SecurityProvider.VerifyPassword(
//        userForCreationDto.Password, existingUser.PasswordHash, existingUser.PasswordSalt);

//        //Act
//        var result = await _userController.Login(userForCreationDto);

//        //Assert
//        Assert.IsType<BadRequestObjectResult>(result);
//    }

//	[Fact]
//	public async Task Login_ReturnsOk_WhenLoginIsSuccessful()
//	{
//		// Arrange
//		var userForCreationDto = new UserForCreationDto { UserName = "ValidUser", Password = "ValidPass123!" };

//		string passwordHash = SecurityProvider.HashPassword("ValidPass123!", out string passwordSalt);

//		var existingUser = new User
//		{
//			UserName = "ValidUser",
//			IsAdmin = true,
//			PasswordHash = passwordHash,
//			PasswordSalt = passwordSalt
//		};

//		_userRepositoryMock.Setup(repo => repo.GetUserByUserNameAsync(userForCreationDto.UserName))
//						   .ReturnsAsync(existingUser);

//		_tokenServiceMock.Setup(tokenService => tokenService.GenerateToken(existingUser))
//						 .Returns("mocked-jwt-token");

//		// Act
//		var result = await _userController.Login(userForCreationDto);

//		// Assert
//		var okResult = Assert.IsType<OkObjectResult>(result);
//		var actualResponse = Assert.IsType<ApiResponse<LoginResponse>>(okResult.Value);

//		Assert.Equal("Login successful.", actualResponse.Message);
//		Assert.NotNull(actualResponse.Data);
//		Assert.Equal("mocked-jwt-token", actualResponse.Data.Token);
//		Assert.Equal(existingUser.UserName, actualResponse.Data.UserDto.UserName);
//	}
//}