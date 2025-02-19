namespace LLFS.LionsChat.Domain.Contracts;

interface IChatroomRepository
{
	Task<List<Chatroom>> GetAllChatroomsAsync();
	Task<Chatroom?> GetChatroomByIdAsync(int id);
	Task AddChatroomAsync(Chatroom chatroom);
	Task<bool> ChatroomExistsAsync(string name);
}