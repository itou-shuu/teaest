using Microsoft.EntityFrameworkCore;
using team.Models;
using team.Entities;

namespace team.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<Account> Accounts { get; set; } = null!;
        public DbSet<Enemy> Enemies { get; set; } = null!;
        public DbSet<EnemyDetail> EnemyDetails { get; set; } = null!;
    }
}