using System.Collections.Generic;
using team.Entities;

namespace team.Models
{
    public class EnemyListViewModel
    {
        public IEnumerable<Enemy> Enemies { get; set; } = new List<Enemy>();
    }
}