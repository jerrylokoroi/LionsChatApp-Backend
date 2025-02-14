using LLFS.LionsChat.Domain.Security;
using LLFS.LionsChat.Domain.Users;
using Microsoft.EntityFrameworkCore;

namespace LLFS.LionsChat.Data.DbContexts;

public class LionsChatDbContext : DbContext
{
    public DbSet<User> Users {  get; set; }

    public LionsChatDbContext(DbContextOptions<LionsChatDbContext> options) : base(options){}

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        SeedAdmin(modelBuilder);
    }

    public void SeedAdmin(ModelBuilder modelBuilder)
    {
        string adminPassword = "LionsChat@2025isComing";
		string passwordSalt;
        string passwordHash = SecurityProvider.HashPassword(adminPassword, out passwordSalt);

        var adminUser = new User
        {
            Id = Guid.NewGuid(),
            UserName = "admin",
			PasswordHash = passwordHash,
			PasswordSalt = passwordSalt,
			IsAdmin = true,
            CreatedAt = DateTime.Now,
            UpdatedAt = DateTime.Now,
        };

		modelBuilder.Entity<User>().HasData(adminUser);

	}
}