using Microsoft.EntityFrameworkCore;

namespace SimpleUserAPI.Infrastructure.DB.SQLite.Models
{
    public class UserDBContext : DbContext
    {
        public DbSet<UserModel> Users { get; set; } = null!;

        public UserDBContext(DbContextOptions<UserDBContext> options) : base(options)
        {
        }
    }
}