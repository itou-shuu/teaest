// 変更対象のファイル：Controllers/EnemyDetailController.cs
using Microsoft.AspNetCore.Mvc;
using team.Data;
using team.Models;
using team.Entities; // Enemy や EnemyDetail を使うために必要
using System.Linq;
using Microsoft.AspNetCore.Authorization;

namespace team.Controllers
{
    [Authorize(AuthenticationSchemes = "MyCookieAuth")]
    public class EnemyDetailController : Controller
    {
        private readonly EnemyDetailModel _enemyDetailModel;
        private readonly ApplicationDbContext _context; // Save用などに残す

        public EnemyDetailController(ApplicationDbContext context)
        {
            _context = context;
            _enemyDetailModel = new EnemyDetailModel(context);
        }

        [HttpGet]
        public IActionResult Manage(int enemyId)
        {
            var detail = _enemyDetailModel.GetOrCreateDetail(enemyId);

            var enemy = _enemyDetailModel.FindEnemy(enemyId);
            if (enemy == null)
            {
                return NotFound();
            }

            ViewBag.EnemyName = enemy.TeamName;
            return View(detail);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Save(EnemyDetail model)
        {
            if (ModelState.IsValid)
            {
                model.Save(_context);

                return RedirectToAction("Index", "Search");
            }

            return RedirectToAction("Manage", new { enemyId = model.EnemyId });
        }
    }
}