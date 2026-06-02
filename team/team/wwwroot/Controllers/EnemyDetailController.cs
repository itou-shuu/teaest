using Microsoft.AspNetCore.Mvc;
using team.Models;
using System.Linq;
using team.wwwroot.Data;

namespace team.Controllers
{
    public class EnemyDetailController : Controller
    {
        private readonly ApplicationDbContext _context;

        public EnemyDetailController(ApplicationDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public IActionResult Manage(int enemyId)
        {
            // DBから詳細データを探す。なければ新規作成用の箱を用意
            var detail = _context.EnemyDetails.FirstOrDefault(d => d.EnemyId == enemyId)
                         ?? new EnemyDetail { EnemyId = enemyId };

            // 画面にチーム名を表示するために取得
            var enemy = _context.Enemies.Find(enemyId);
            if (enemy == null) return NotFound();

            ViewBag.EnemyName = enemy.TeamName;
            return View(detail);
        }

        [HttpPost]
        public IActionResult Save(EnemyDetail model)
        {
            if (ModelState.IsValid)
            {
                if (model.Id == 0)
                {
                    _context.EnemyDetails.Add(model);
                }
                else
                {
                    _context.EnemyDetails.Update(model);
                }

                _context.SaveChanges();
                // 保存後は一覧画面に戻る
                return RedirectToAction("Index", "Search");
            }
            return View("Manage", model);
        }
    }
}