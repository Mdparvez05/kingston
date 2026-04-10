using Microsoft.EntityFrameworkCore;
using kingston.Models;

namespace kingston.Data
{
    public class AppDbContext :DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }
        public DbSet<Item> Items { get; set; }
    }
}
