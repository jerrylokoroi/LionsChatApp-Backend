using LLFS.LionsChat.Domain.Base;
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace LLFS.LionsChat.Domain.Models;

public class Message : BaseEntity
{
    [Key]
    public Guid ChatroomId { get; set; }
    public string Content { get; set; }

    [ForeignKey("ChatroomId")]
    public Chatroom Chatroom { get; set; }
}
