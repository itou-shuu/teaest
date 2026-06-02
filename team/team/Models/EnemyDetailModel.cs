using System.Linq;
using team.Data;
using team.Entities; // Enemy や EnemyDetail の場所に合わせて調整してください

namespace team.Models
{
    public class EnemyDetailModel
    {
        private readonly ApplicationDbContext _context;

        public EnemyDetailModel(ApplicationDbContext context)
        {
            _context = context;
        }

        // データの取得、または新規作成
        public EnemyDetail GetOrCreateDetail(int enemyId)
        {
            return _context.EnemyDetails.FirstOrDefault(d => d.EnemyId == enemyId)
                   ?? new EnemyDetail { EnemyId = enemyId };
        }

        // 対戦相手の基本情報を検索
        public Enemy? FindEnemy(int enemyId)
        {
            return _context.Enemies.FirstOrDefault(e => e.Id == enemyId);
        }

        // ★新しく追加：データの保存（追加・更新）処理
        public void SaveDetail(EnemyDetail detail)
        {
            if (detail.Id == 0)
            {
                _context.EnemyDetails.Add(detail);
            }
            else
            {
                _context.EnemyDetails.Update(detail);
            }
            _context.SaveChanges();
        }
    }
}