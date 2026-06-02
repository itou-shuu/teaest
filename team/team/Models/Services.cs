using System.Linq;
using team.Data;
using team.Models;

namespace team.Services 
{
    public class EnemyDetailService
    {
        private readonly ApplicationDbContext _context;

        public EnemyDetailService(ApplicationDbContext context)
        {
            _context = context;
        }

        // データの取得、または新規作成
        public EnemyDetail GetOrCreate(int enemyId)
        {
            return _context.EnemyDetails.FirstOrDefault(d => d.EnemyId == enemyId)
                   ?? new EnemyDetail { EnemyId = enemyId };
        }

        // データの保存（追加・更新）
        public void Save(EnemyDetail detail)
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