using LLFS.LionsChat.Domain.Models;
using LLFS.LionsChat.Domain.Security;
using Microsoft.EntityFrameworkCore;

namespace LLFS.LionsChat.Data.DbContexts;

public class LionsChatDbContext : DbContext
{
    public DbSet<User> Users { get; set; }
    public DbSet<Chatroom> Chatrooms { get; set; }
    public DbSet<Message> Messages { get; set; }

    public LionsChatDbContext(DbContextOptions<LionsChatDbContext> options) : base(options) { }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Chatroom>()
            .HasMany(m => m.Messages)
            .WithOne(c => c.Chatroom)
            .HasForeignKey(f => f.ChatroomId)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<Message>()
            .HasKey(m => m.Id);

        SeedAdminUser(modelBuilder);
        SeedDefaultChatroom(modelBuilder);
    }

    public static void SeedAdminUser(ModelBuilder modelBuilder)
    {
        string adminPassword = "LionsChat@2025isComing";
        string adminPasswordHash = SecurityProvider.HashPassword(adminPassword, out string passwordSalt);

        var adminUser = new User
        {
            Id = Guid.NewGuid(),
            UserName = "admin",
            PasswordHash = adminPasswordHash,
            PasswordSalt = passwordSalt,
            IsAdmin = true,
            CreatedAt = DateTime.Now,
            UpdatedAt = DateTime.Now,
        };

        modelBuilder.Entity<User>().HasData(adminUser);
    }

    public static void SeedDefaultChatroom(ModelBuilder modelBuilder)
    {
        var defaultChatroom = new Chatroom
        {
            Id = Guid.NewGuid(),
            Name = "Lions Chat Room",
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        };

        modelBuilder.Entity<Chatroom>().HasData(defaultChatroom);
    }
}
