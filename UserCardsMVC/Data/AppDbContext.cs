using Microsoft.EntityFrameworkCore;
using UserCardsMVC.Models;

namespace UserCardsMVC.Data
{
    public class AppDbContext : DbContext
    {
        public DbSet<UserProfile> Users => Set<UserProfile>();

        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }
    }
}
