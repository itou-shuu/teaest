using System.Collections.Generic;
using System.Linq;
using team.Data;
using team.Entities;

namespace team.Models
{
    public class EnemyModel
    {
        private readonly ApplicationDbContext _context;

        public EnemyModel(ApplicationDbContext context)
        {
            _context = context;
        }

        public List<Enemy> GetMyEnemies(int userId, string searchString = "")
        {
            var query = _context.Enemies.Where(e => e.UserId == userId);

            if (!string.IsNullOrEmpty(searchString))
            {
                query = query.Where(e => e.Name.Contains(searchString) ||
                                         e.AlphabetName.Contains(searchString) ||
                                         e.TeamName.Contains(searchString) ||
                                         e.Memo.Contains(searchString));
            }

            return query.ToList();
        }

        public Enemy? GetByIdWithSecurity(int id, int userId)
        {
            return _context.Enemies.FirstOrDefault(e => e.Id == id && e.UserId == userId);
        }

        public void Upsert(Enemy enemy)
        {
            if (enemy.Id == 0)
            {
                _context.Enemies.Add(enemy);
            }
            else
            {
                _context.Enemies.Update(enemy);
            }
            _context.SaveChanges();
        }

        public void DeleteIfOwner(int id, int userId)
        {
            var enemy = _context.Enemies.FirstOrDefault(e => e.Id == id && e.UserId == userId);
            if (enemy != null)
            {
                _context.Enemies.Remove(enemy);
                _context.SaveChanges();
            }
        }
    }
}