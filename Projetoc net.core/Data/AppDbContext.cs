using Microsoft.EntityFrameworkCore;
using Projetoc_net.core.Models;

namespace Projetoc_net.core.Data
{
    public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
    {
        public DbSet<Character> Characters => Set<Character>();
    }
}
