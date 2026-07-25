using Jwtlearner.Entities;
using Microsoft.EntityFrameworkCore;

namespace Jwtlearner.Data
{
    public class ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : DbContext(options)
    {
        public DbSet<User> Users { get; set; }
    }
}
