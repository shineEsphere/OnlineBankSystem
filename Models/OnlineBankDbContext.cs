using Microsoft.EntityFrameworkCore;

namespace OnlineBankSystem.Models
{
    public class OnlineBankDbContext : DbContext
    {
        public OnlineBankDbContext(DbContextOptions<OnlineBankDbContext> options) : base(options) { }

        public DbSet<Payment> Payments { get; set; }

        // <-- add this line
        public DbSet<AppUser> Users { get; set; }
    }
}
