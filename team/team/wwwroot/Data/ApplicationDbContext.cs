using Microsoft.EntityFrameworkCore;
using team.Models;

namespace team.Data
{
    // DbContext は「データベースそのもの」を表すクラスです
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        // ここに書いたモデルが、データベースの「テーブル（表）」になります
        public DbSet<Account> Accounts { get; set; }
        public DbSet<Enemy> Enemies { get; set; }
        public DbSet<EnemyDetail> EnemyDetails { get; set; }
    }
}