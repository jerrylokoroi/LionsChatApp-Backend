using LLFS.LionsChat.Domain.Models;

namespace LLFS.LionsChat.Domain.Contracts;

public interface IChatroomRepository
{
	Task<List<Chatroom>> GetAllChatroomsAsync();
	Task<Chatroom?> GetChatroomByIdAsync(Guid id);
	Task AddChatroomAsync(Chatroom chatroom);
	Task<bool> ChatroomExistsAsync(string name);
	Task DeleteChatroom(Chatroom chatroom);
}