using Microsoft.EntityFrameworkCore;
using team.Models;
using team.Entities;

namespace team.Data//このファイル（クラス）が所属する住所を定義
{
    public class ApplicationDbContext : DbContext//ApplicationDbContext という名前のクラスを定義
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)//設定情報を外部から受け取り、それをそのまま親クラス（base である DbContext）に引き渡して初期化
        {
        }

        public DbSet<Account> Accounts { get; set; } = null!;//データベース内に Accounts という名前のテーブル（表）を作成・管理するための窓口
        public DbSet<Enemy> Enemies { get; set; } = null!;//基本情報を保存するテーブルを作成・管理する窓口
        public DbSet<EnemyDetail> EnemyDetails { get; set; } = null!;//詳細情報を保存するテーブルを作成・管理する窓口
    }
}