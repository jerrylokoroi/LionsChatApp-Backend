//using LLFS.LionsChat.API.Controllers;
//using LLFS.LionsChat.Application.Hubs;
//using LLFS.LionsChat.Domain.Contracts;
//using LLFS.LionsChat.Domain.Models;
//using LLFS.LionsChatApp.Application.Response;
//using Microsoft.AspNetCore.Http;
//using Microsoft.AspNetCore.Mvc;
//using Microsoft.AspNetCore.SignalR;
//using Moq;
//using System.Security.Claims;

//namespace LLFS.LionsChat.API.Tests.Controllers;

//public class ChatroomControllerTests
//{
//	private readonly Mock<IChatroomRepository> _chatroomRepositoryMock;
//	private readonly Mock<IUserRepository> _userRepositoryMock;
//	private readonly Mock<IMessageRepository> _messageRepositoryMock;
//	private readonly Mock<IHubContext<LionsChatHub>> _hubContextMock;
//	private readonly ChatroomController _chatroomController;

//	public ChatroomControllerTests()
//	{
//		_chatroomRepositoryMock = new Mock<IChatroomRepository>();
//		_userRepositoryMock = new Mock<IUserRepository>();
//		_messageRepositoryMock = new Mock<IMessageRepository>();
//		_hubContextMock = new Mock<IHubContext<LionsChatHub>>();
//		_chatroomController = new ChatroomController(_chatroomRepositoryMock.Object, _userRepositoryMock.Object, _messageRepositoryMock.Object, _hubContextMock.Object);
//	}

//	[Fact]
//	public async Task GetAllChatrooms_ReturnsNotFound_WhenNoChatroomsExist()
//	{
//		// Arrange
//		_chatroomRepositoryMock.Setup(repo => repo.GetAllChatroomsAsync())
//			.ReturnsAsync(new List<Chatroom>());

//		// Act
//		var result = await _chatroomController.GetAllChatrooms();

//		// Assert
//		var notFoundResult = Assert.IsType<NotFoundObjectResult>(result);
//		var response = Assert.IsType<ApiResponse<Chatroom>>(notFoundResult.Value);
//		Assert.Equal("No chatrooms found.", response.Message);
//	}

//	[Fact]
//	public async Task GetAllChatrooms_ReturnsOk_WhenChatroomsExist()
//	{
//		// Arrange
//		var chatrooms = new List<Chatroom>
//		{
//			new Chatroom { Name = "DL" },
//			new Chatroom { Name = "LL" }
//		};
//		_chatroomRepositoryMock.Setup(repo => repo.GetAllChatroomsAsync())
//			.ReturnsAsync(chatrooms);

//		// Act
//		var result = await _chatroomController.GetAllChatrooms();

//		// Assert
//		var okResult = Assert.IsType<OkObjectResult>(result);
//		var response = Assert.IsType<ApiResponse<List<Chatroom>>>(okResult.Value);
//		Assert.NotNull(response.Data);
//		Assert.Equal("Chatrooms retrieved successfully.", response.Message);
//	}

//	[Fact]
//	public async Task GetChatroomById_ReturnsNotFound_WhenChatroomDoesNotExist()
//	{
//		// Arrange
//		var chatroomId = Guid.NewGuid();
//		_chatroomRepositoryMock.Setup(repo => repo.GetChatroomByIdAsync(chatroomId))
//			.ReturnsAsync((Chatroom)null);

//		// Act
//		var result = await _chatroomController.GetChatroomById(chatroomId);

//		// Assert
//		var notFoundResult = Assert.IsType<NotFoundObjectResult>(result);
//		var response = Assert.IsType<ApiResponse<Chatroom>>(notFoundResult.Value);
//		Assert.Equal("Chatroom not found.", response.Message);
//	}

//	[Fact]
//	public async Task GetChatroomById_ReturnsOk_WhenChatroomExists()
//	{
//		// Arrange
//		var chatroomId = Guid.NewGuid();
//		var chatroom = new Chatroom { Id = chatroomId, Name = "DL" };
//		_chatroomRepositoryMock.Setup(repo => repo.GetChatroomByIdAsync(chatroomId))
//			.ReturnsAsync(chatroom);

//		// Act
//		var result = await _chatroomController.GetChatroomById(chatroomId);

//		// Assert
//		var okResult = Assert.IsType<OkObjectResult>(result);
//		var response = Assert.IsType<ApiResponse<Chatroom>>(okResult.Value);
//		Assert.NotNull(response.Data);
//		Assert.Equal("Chatroom retrieved successfully.", response.Message);
//	}

//	[Fact]
//	public async Task AddChatroom_ReturnsBadRequest_WhenChatroomNameIsMissing()
//	{
//		// Arrange
//		var chatroom = new Chatroom { Name = "" };

//		var userId = Guid.NewGuid();
//		var userClaims = new List<Claim>
//			{
//				new Claim(ClaimTypes.NameIdentifier, userId.ToString()),
//				new Claim("IsAdmin", "true")
//			};
//		var identity = new ClaimsIdentity(userClaims, "TestAuthType");
//		var claimsPrincipal = new ClaimsPrincipal(identity);

//		_chatroomController.ControllerContext = new ControllerContext
//		{
//			HttpContext = new DefaultHttpContext { User = claimsPrincipal }
//		};

//		_userRepositoryMock.Setup(repo => repo.GetUserByIdAsync(userId))
//			.ReturnsAsync(new User { Id = userId, IsAdmin = true });

//		// Act
//		var result = await _chatroomController.AddChatroom(chatroom);

//		// Assert
//		var badRequestResult = Assert.IsType<BadRequestObjectResult>(result);
//		var response = Assert.IsType<ApiResponse<Chatroom>>(badRequestResult.Value);
//		Assert.Equal("Chatroom name is required.", response.Message);
//	}

//	[Fact]
//	public async Task AddChatroom_ReturnsConflict_WhenChatroomAlreadyExists()
//	{
//		// Arrange
//		var chatroom = new Chatroom { Name = "Futura" };

//		var userId = Guid.NewGuid();
//		var userClaims = new List<Claim>
//	{
//		new Claim(ClaimTypes.NameIdentifier, userId.ToString()),
//		new Claim("IsAdmin", "true")
//	};
//		var identity = new ClaimsIdentity(userClaims, "TestAuthType");
//		var claimsPrincipal = new ClaimsPrincipal(identity);

//		_chatroomController.ControllerContext = new ControllerContext
//		{
//			HttpContext = new DefaultHttpContext { User = claimsPrincipal }
//		};

//		_userRepositoryMock.Setup(repo => repo.GetUserByIdAsync(userId))
//			.ReturnsAsync(new User { Id = userId, IsAdmin = true });

//		_chatroomRepositoryMock.Setup(repo => repo.ChatroomExistsAsync(chatroom.Name))
//			.ReturnsAsync(true); 

//		// Act
//		var result = await _chatroomController.AddChatroom(chatroom);

//		// Assert
//		var conflictResult = Assert.IsType<ConflictObjectResult>(result);
//		var response = Assert.IsType<ApiResponse<Chatroom>>(conflictResult.Value);
//		Assert.Equal("Chatroom already exists.", response.Message);
//	}


//	[Fact]
//	public async Task AddChatroom_ReturnsBadRequest_WhenMemberDoesNotExist()
//	{
//		// Arrange
//		var chatroom = new Chatroom
//		{
//			Name = "FutuLions",
//			Members = new List<User>
//		{
//			new User { UserName = "Kabiru" }
//		}
//		};

//		var userId = Guid.NewGuid();
//		var userClaims = new List<Claim>
//	{
//		new Claim(ClaimTypes.NameIdentifier, userId.ToString()),
//		new Claim("IsAdmin", "true")
//	};
//		var identity = new ClaimsIdentity(userClaims, "TestAuthType");
//		var claimsPrincipal = new ClaimsPrincipal(identity);

//		_chatroomController.ControllerContext = new ControllerContext
//		{
//			HttpContext = new DefaultHttpContext { User = claimsPrincipal }
//		};

//		_userRepositoryMock.Setup(repo => repo.GetUserByIdAsync(userId))
//			.ReturnsAsync(new User { Id = userId, IsAdmin = true });

//		_userRepositoryMock.Setup(repo => repo.GetUserByUserNameAsync("Kabiru"))
//			.ReturnsAsync((User)null);

//		// Act
//		var result = await _chatroomController.AddChatroom(chatroom);

//		// Assert
//		var badRequestResult = Assert.IsType<BadRequestObjectResult>(result);
//		var response = Assert.IsType<ApiResponse<Chatroom>>(badRequestResult.Value);
//		Assert.Equal("User 'Kabiru' does not exist.", response.Message);
//	}


//	[Fact]
//	public async Task AddChatroom_ReturnsForbidden_WhenUserIsNotAdmin()
//	{
//		// Arrange
//		var chatroom = new Chatroom { Name = "BlockC" };
//		var userId = Guid.NewGuid();
//		var userClaims = new List<Claim>
//		{
//			new Claim(ClaimTypes.NameIdentifier, userId.ToString()),
//			new Claim("IsAdmin", "false")
//		};
//		var identity = new ClaimsIdentity(userClaims, "TestAuthType");
//		var claimsPrincipal = new ClaimsPrincipal(identity);

//		_chatroomController.ControllerContext = new ControllerContext
//		{
//			HttpContext = new DefaultHttpContext { User = claimsPrincipal }
//		};

//		_userRepositoryMock.Setup(repo => repo.GetUserByIdAsync(userId))
//			.ReturnsAsync(new User { Id = userId, IsAdmin = false });

//		// Act
//		var result = await _chatroomController.AddChatroom(chatroom);

//		// Assert
//		var forbiddenResult = Assert.IsType<ObjectResult>(result);
//		Assert.Equal(StatusCodes.Status403Forbidden, forbiddenResult.StatusCode);
//		var response = Assert.IsType<ApiResponse<Chatroom>>(forbiddenResult.Value);
//		Assert.Equal("Only administrators can create chatrooms.", response.Message);
//	}

//	[Fact]
//	public async Task AddChatroom_ReturnsCreated_WhenUserIsAdmin()
//	{
//		// Arrange
//		var chatroom = new Chatroom { Name = "BlockC" };
//		var userId = Guid.NewGuid();
//		var userClaims = new List<Claim>
//		{
//			new Claim(ClaimTypes.NameIdentifier, userId.ToString()),
//			new Claim("IsAdmin", "true")
//		};
//		var identity = new ClaimsIdentity(userClaims, "TestAuthType");
//		var claimsPrincipal = new ClaimsPrincipal(identity);

//		_chatroomController.ControllerContext = new ControllerContext
//		{
//			HttpContext = new DefaultHttpContext { User = claimsPrincipal }
//		};

//		_userRepositoryMock.Setup(repo => repo.GetUserByIdAsync(userId))
//			.ReturnsAsync(new User { Id = userId, IsAdmin = true });
//		_chatroomRepositoryMock.Setup(repo => repo.ChatroomExistsAsync(chatroom.Name))
//			.ReturnsAsync(false);

//		// Act
//		var result = await _chatroomController.AddChatroom(chatroom);

//		// Assert
//		var createdAtResult = Assert.IsType<CreatedAtActionResult>(result);
//		var response = Assert.IsType<ApiResponse<Chatroom>>(createdAtResult.Value);
//		Assert.Equal("Chatroom added successfully.", response.Message);
//	}

//	[Fact]
//	public async Task DeleteChatroom_ReturnsNotFound_WhenChatroomDoesNotExist()
//	{
//		// Arrange
//		var chatroomId = Guid.NewGuid();
//		var userId = Guid.NewGuid();
//		var userClaims = new List<Claim>
//		{
//			new Claim(ClaimTypes.NameIdentifier, userId.ToString()),
//			new Claim("IsAdmin", "true")
//		};
//		var identity = new ClaimsIdentity(userClaims, "TestAuthType");
//		var claimsPrincipal = new ClaimsPrincipal(identity);

//		_chatroomController.ControllerContext = new ControllerContext
//		{
//			HttpContext = new DefaultHttpContext { User = claimsPrincipal }
//		};

//		var adminUser = new User { Id = userId, IsAdmin = true };
//		_userRepositoryMock.Setup(repo => repo.GetUserByIdAsync(userId))
//			.ReturnsAsync(adminUser);

//		_chatroomRepositoryMock.Setup(repo => repo.GetChatroomByIdAsync(chatroomId))
//			.ReturnsAsync((Chatroom)null);

//		// Act
//		var result = await _chatroomController.DeleteChatroom(chatroomId);

//		// Assert
//		var notFoundResult = Assert.IsType<NotFoundObjectResult>(result);
//		var response = Assert.IsType<ApiResponse<Chatroom>>(notFoundResult.Value);
//		Assert.Equal("Chatroom not found.", response.Message);
//	}

//	[Fact]
//	public async Task DeleteChatroom_ReturnsForbidden_WhenUserIsNotAdmin()
//	{
//		// Arrange
//		var chatroomId = Guid.NewGuid();
//		var userId = Guid.NewGuid();
//		var userClaims = new List<Claim>
//		{
//			new Claim(ClaimTypes.NameIdentifier, userId.ToString()),
//			new Claim("IsAdmin", "false")
//		};
//		var identity = new ClaimsIdentity(userClaims, "TestAuthType");
//		var claimsPrincipal = new ClaimsPrincipal(identity);

//		_chatroomController.ControllerContext = new ControllerContext
//		{
//			HttpContext = new DefaultHttpContext { User = claimsPrincipal }
//		};

//		_userRepositoryMock.Setup(repo => repo.GetUserByIdAsync(userId))
//			.ReturnsAsync(new User { Id = userId, IsAdmin = false });

//		// Act
//		var result = await _chatroomController.DeleteChatroom(chatroomId);

//		// Assert
//		var forbiddenResult = Assert.IsType<ObjectResult>(result);
//		Assert.Equal(StatusCodes.Status403Forbidden, forbiddenResult.StatusCode);
//		var response = Assert.IsType<ApiResponse<Chatroom>>(forbiddenResult.Value);
//		Assert.Equal("Only administrators can delete chatrooms.", response.Message);
//	}

//	[Fact]
//	public async Task DeleteChatroom_ReturnsOk_WhenChatroomIsDeletedSuccessfully()
//	{
//		// Arrange
//		var chatroomId = Guid.NewGuid();
//		var userId = Guid.NewGuid();
//		var userClaims = new List<Claim>
//		{
//			new Claim(ClaimTypes.NameIdentifier, userId.ToString()),
//			new Claim("IsAdmin", "true")
//		};
//		var identity = new ClaimsIdentity(userClaims, "TestAuthType");
//		var claimsPrincipal = new ClaimsPrincipal(identity);

//		_chatroomController.ControllerContext = new ControllerContext
//		{
//			HttpContext = new DefaultHttpContext { User = claimsPrincipal }
//		};

//		var chatroom = new Chatroom { Id = chatroomId, Name = "DL" };
//		_chatroomRepositoryMock.Setup(repo => repo.GetChatroomByIdAsync(chatroomId))
//			.ReturnsAsync(chatroom);

//		_userRepositoryMock.Setup(repo => repo.GetUserByIdAsync(userId))
//			.ReturnsAsync(new User { Id = userId, IsAdmin = true });

//		// Act
//		var result = await _chatroomController.DeleteChatroom(chatroomId);

//		// Assert
//		var okResult = Assert.IsType<OkObjectResult>(result);
//		var response = Assert.IsType<ApiResponse<Chatroom>>(okResult.Value);
//		Assert.Equal("Chatroom deleted successfully.", response.Message);
//	}
//}