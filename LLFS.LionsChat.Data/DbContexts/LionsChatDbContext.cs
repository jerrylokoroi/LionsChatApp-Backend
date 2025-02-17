using LLFS.LionsChat.Domain.Security;
using LLFS.LionsChat.Domain.Users;
using Microsoft.EntityFrameworkCore;

namespace LLFS.LionsChat.Data.DbContexts;

public class LionsChatDbContext : DbContext
{
	public DbSet<User> Users { get; set; }

	public LionsChatDbContext(DbContextOptions<LionsChatDbContext> options) : base(options) { }

	protected override void OnModelCreating(ModelBuilder modelBuilder)
	{
		base.OnModelCreating(modelBuilder);

		SeedUsers(modelBuilder);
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

		modelBuilder.Entity<User>().HasData(adminUser, normalUser);
	}
}