using LLFS.LionsChat.Domain.Users;
using Microsoft.EntityFrameworkCore;

namespace LLFS.LionsChat.Data.DbContexts;

public class LionsChatDbContext : DbContext
{
    public DbSet<User> Users {  get; set; }

    public LionsChatDbContext(DbContextOptions<LionsChatDbContext> options) : base(options)
    {
        
    }
}