using LLFS.LionsChat.API.Controllers;
using LLFS.LionsChat.Domain.Contracts;
using LLFS.LionsChat.Domain.Models;
using LLFS.LionsChat.Domain.Users;
using Microsoft.AspNetCore.Mvc;
using Moq;

namespace LLFS.LionsChat.API.Tests.Controllers;

public class ChatroomControllerTests
{
	private readonly Mock<IChatroomRepository> _chatroomRepositoryMock;
	private readonly Mock<IUserRepository> _userRepositoryMock;
	private readonly ChatroomController _chatroomController;

	public ChatroomControllerTests()
	{
		_chatroomRepositoryMock = new Mock<IChatroomRepository>();
		_userRepositoryMock = new Mock<IUserRepository>();
		_chatroomController = new ChatroomController(_chatroomRepositoryMock.Object, _userRepositoryMock.Object);
	}

	[Fact]
	public async Task GetAllChatrooms_ReturnsNotFound_WhenNoChatroomsExist()
	{
		// Arrange
		_chatroomRepositoryMock.Setup(repo => repo.GetAllChatroomsAsync())
			.ReturnsAsync(new List<Chatroom>());

		// Act
		var result = await _chatroomController.GetAllChatrooms();

		// Assert
		var notFoundResult = Assert.IsType<NotFoundObjectResult>(result);
		var response = Assert.IsType<ApiResponse<Chatroom>>(notFoundResult.Value);
		Assert.Equal("No chatrooms found.", response.Message);
	}

	[Fact]
	public async Task GetAllChatrooms_ReturnsOk_WhenChatroomsExist()
	{
		// Arrange
		var chatrooms = new List<Chatroom>
		{
			new Chatroom { Name = "DL" },
			new Chatroom { Name = "LL" }
		};
		_chatroomRepositoryMock.Setup(repo => repo.GetAllChatroomsAsync())
			.ReturnsAsync(chatrooms);

		// Act
		var result = await _chatroomController.GetAllChatrooms();

		// Assert
		var okResult = Assert.IsType<OkObjectResult>(result);
		var response = Assert.IsType<ApiResponse<List<Chatroom>>>(okResult.Value); 
		Assert.NotNull(response.Data);
		Assert.Equal("Chatrooms retrieved successfully.", response.Message);
	}

	[Fact]
	public async Task GetChatroomById_ReturnsNotFound_WhenChatroomDoesNotExist()
	{
		// Arrange
		var chatroomId = Guid.NewGuid();
		_chatroomRepositoryMock.Setup(repo => repo.GetChatroomByIdAsync(chatroomId))
			.ReturnsAsync((Chatroom)null);

		// Act
		var result = await _chatroomController.GetChatroomById(chatroomId);

		// Assert
		var notFoundResult = Assert.IsType<NotFoundObjectResult>(result);
		var response = Assert.IsType<ApiResponse<Chatroom>>(notFoundResult.Value);
		Assert.Equal("Chatroom not found.", response.Message);
	}

	[Fact]
	public async Task GetChatroomById_ReturnsOk_WhenChatroomExists()
	{
		// Arrange
		var chatroomId = Guid.NewGuid();
		var chatroom = new Chatroom { Id = chatroomId, Name = "DL" };
		_chatroomRepositoryMock.Setup(repo => repo.GetChatroomByIdAsync(chatroomId))
			.ReturnsAsync(chatroom);

		// Act
		var result = await _chatroomController.GetChatroomById(chatroomId);

		// Assert
		var okResult = Assert.IsType<OkObjectResult>(result);
		var response = Assert.IsType<ApiResponse<Chatroom>>(okResult.Value);
		Assert.NotNull(response.Data);
		Assert.Equal("Chatroom retrieved successfully.", response.Message);
	}

	[Fact]
	public async Task AddChatroom_ReturnsBadRequest_WhenChatroomNameIsMissing()
	{
		// Arrange
		var chatroom = new Chatroom { Name = "" };

		// Act
		var result = await _chatroomController.AddChatroom(chatroom);

		// Assert
		var badRequestResult = Assert.IsType<BadRequestObjectResult>(result);
		var response = Assert.IsType<ApiResponse<Chatroom>>(badRequestResult.Value);
		Assert.Equal("Chatroom name is required.", response.Message);
	}

	[Fact]
	public async Task AddChatroom_ReturnsConflict_WhenChatroomAlreadyExists()
	{
		// Arrange
		var chatroom = new Chatroom { Name = "Futura" };
		_chatroomRepositoryMock.Setup(repo => repo.ChatroomExistsAsync(chatroom.Name))
			.ReturnsAsync(true);

		// Act
		var result = await _chatroomController.AddChatroom(chatroom);

		// Assert
		var conflictResult = Assert.IsType<ConflictObjectResult>(result);
		var response = Assert.IsType<ApiResponse<Chatroom>>(conflictResult.Value);
		Assert.Equal("Chatroom already exists.", response.Message);
	}

	[Fact]
	public async Task AddChatroom_ReturnsBadRequest_WhenMemberDoesNotExist()
	{
		// Arrange
		var chatroom = new Chatroom
		{
			Name = "FutuLions",
			Members = new List<User>
			{
				new User { UserName = "Kabiru" }
			}
		};
		_userRepositoryMock.Setup(repo => repo.GetUserByUserNameAsync("Kabiru"))
			.ReturnsAsync((User)null);

		// Act
		var result = await _chatroomController.AddChatroom(chatroom);

		// Assert
		var badRequestResult = Assert.IsType<BadRequestObjectResult>(result);
		var response = Assert.IsType<ApiResponse<Chatroom>>(badRequestResult.Value);
		Assert.Equal("User 'Kabiru' does not exist.", response.Message);
	}

	[Fact]
	public async Task AddChatroom_ReturnsCreated_WhenChatroomIsAddedSuccessfully()
	{
		// Arrange
		var chatroom = new Chatroom { Name = "BlockC" };
		_chatroomRepositoryMock.Setup(repo => repo.ChatroomExistsAsync(chatroom.Name))
			.ReturnsAsync(false);

		// Act
		var result = await _chatroomController.AddChatroom(chatroom);

		// Assert
		var createdAtResult = Assert.IsType<CreatedAtActionResult>(result);
		var response = Assert.IsType<ApiResponse<Chatroom>>(createdAtResult.Value);
		Assert.Equal("Chatroom added successfully.", response.Message);
	}

	[Fact]
	public async Task DeleteChatroom_ReturnsNotFound_WhenChatroomDoesNotExist()
	{
		// Arrange
		var chatroomId = Guid.NewGuid();
		_chatroomRepositoryMock.Setup(repo => repo.GetChatroomByIdAsync(chatroomId))
			.ReturnsAsync((Chatroom)null);

		// Act
		var result = await _chatroomController.DeleteChatroom(chatroomId);

		// Assert
		var notFoundResult = Assert.IsType<NotFoundObjectResult>(result);
		var response = Assert.IsType<ApiResponse<Chatroom>>(notFoundResult.Value);
		Assert.Equal("Chatroom not found.", response.Message);
	}

	[Fact]
	public async Task DeleteChatroom_ReturnsOk_WhenChatroomIsDeletedSuccessfully()
	{
		// Arrange
		var chatroomId = Guid.NewGuid();
		var chatroom = new Chatroom { Id = chatroomId, Name = "DL" };
		_chatroomRepositoryMock.Setup(repo => repo.GetChatroomByIdAsync(chatroomId))
			.ReturnsAsync(chatroom);

		// Act
		var result = await _chatroomController.DeleteChatroom(chatroomId);

		// Assert
		var okResult = Assert.IsType<OkObjectResult>(result);
		var response = Assert.IsType<ApiResponse<Chatroom>>(okResult.Value);
		Assert.Equal("Chatroom deleted successfully.", response.Message);
	}
}