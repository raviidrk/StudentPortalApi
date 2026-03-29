using Microsoft.EntityFrameworkCore;
using StudentPortalApi.Model;

namespace StudentPortalApi.Context
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

     
        public DbSet<User> Users { get; set; }
        public DbSet<Token> RefreshToken { get; set; }

    }
}
