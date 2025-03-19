using LLFS.LionsChat.Domain.Models;
using System.Security.Cryptography.X509Certificates;

namespace LLFS.LionsChat.Application.Chatrooms.Create;

public class ChatroomForCreationDto
{
    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public List<MemberDto>? Members { get; set; } = null;

    public class MemberDto
    {
        public string UserName { get; set; } = string.Empty;
    }
}