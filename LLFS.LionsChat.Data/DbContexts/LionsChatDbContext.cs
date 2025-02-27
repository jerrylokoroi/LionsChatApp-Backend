using LLFS.LionsChat.Domain.Models;
using LLFS.LionsChat.Domain.Security;
using LLFS.LionsChat.Domain.Users;
using LLFS.LionsChat.Domain.Validation;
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

		SeedUsers(modelBuilder);
        SeedChatrooms(modelBuilder);
    }

    public static void SeedUsers(ModelBuilder modelBuilder)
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

        string userPassword = "LionsChat@2025isComing";
        string userPasswordHash = SecurityProvider.HashPassword(userPassword, out string userPasswordSalt);

        var normalUser = new User
        {
            Id = Guid.NewGuid(),
            UserName = "user",
            PasswordHash = userPasswordHash,
            PasswordSalt = userPasswordSalt,
            IsAdmin = false,
            CreatedAt = DateTime.Now,
            UpdatedAt = DateTime.Now,
        };

        // Weak User (should be skipped if invalid)
        string weakUserPassword = "jerb";
        if (RegistrationValidator.IsValidUserName("j") && RegistrationValidator.IsValidPassword(weakUserPassword))
        {
            string weakUserPasswordHash = SecurityProvider.HashPassword(weakUserPassword, out string weakUserPasswordSalt);
            var weakUser = new User
            {
                Id = Guid.NewGuid(),
                UserName = "j",
                PasswordHash = weakUserPasswordHash,
                PasswordSalt = weakUserPasswordSalt,
                IsAdmin = false,
                CreatedAt = DateTime.Now,
                UpdatedAt = DateTime.Now,
            };
            modelBuilder.Entity<User>().HasData(weakUser);
        }

        // Strong User (only added if valid)
        string strongUserPassword = "Welcome@2025";
        if (RegistrationValidator.IsValidUserName("Jerry") && RegistrationValidator.IsValidPassword(strongUserPassword))
        {
            string strongUserPasswordHash = SecurityProvider.HashPassword(strongUserPassword, out string strongUserPasswordSalt);
            var strongUser = new User
            {
                Id = Guid.NewGuid(),
                UserName = "Jerry",
                PasswordHash = strongUserPasswordHash,
                PasswordSalt = strongUserPasswordSalt,
                IsAdmin = false,
                CreatedAt = DateTime.Now,
                UpdatedAt = DateTime.Now,
            };
            modelBuilder.Entity<User>().HasData(strongUser);
        }

        modelBuilder.Entity<User>().HasData(adminUser, normalUser);
    }

    public static void SeedChatrooms(ModelBuilder modelBuilder)
    {
        var chatrooms = new List<Chatroom>
    {
        new Chatroom
        {
            Id = Guid.NewGuid(),
            Name = "Digital Lions",
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        },
        new Chatroom
        {
            Id = Guid.NewGuid(),
            Name = "Futura Lions",
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        },
        new Chatroom
        {
            Id = Guid.NewGuid(),
            Name = "Loropio Gaming",
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        }
    };

        modelBuilder.Entity<Chatroom>().HasData(chatrooms);
    }
}