using System.Linq;
using team.Data;
using team.Entities;

namespace team.Models
{
    public class EnemyDetailModel
    {
        private readonly ApplicationDbContext _context;

        public EnemyDetailModel(ApplicationDbContext context)
        {
            _context = context;
        }

        public Enemy? FindEnemy(int enemyId)
        {
            return _context.Enemies.Find(enemyId);
        }

        public EnemyDetail GetOrCreateDetail(int enemyId)
        {
            return EnemyDetail.GetOrCreate(_context, enemyId);
        }

        public EnemyDetail? GetDetailWithSecurity(int id, int userId)
        {
            return _context.EnemyDetails
                           .FirstOrDefault(d => d.Id == id);
        }
    }
}