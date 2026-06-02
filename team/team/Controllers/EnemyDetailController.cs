using Microsoft.AspNetCore.Mvc;
using team.Data;
using team.Models;
using team.Entities;
using System.Linq;
using Microsoft.AspNetCore.Authorization;

namespace team.Controllers
{
    [Authorize(AuthenticationSchemes = "MyCookieAuth")]
    public class EnemyDetailController : Controller
    {
        private readonly EnemyDetailModel _enemyDetailModel;
        private readonly ApplicationDbContext _context;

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

            var viewModel = new EnemyDetailViewModel
            {
                Id = detail.Id,
                EnemyId = detail.EnemyId,
                TeamName = enemy.TeamName, 
                Achievement = detail.Achievement,
                MatchResult = detail.MatchResult,
                VideoContent = detail.VideoContent,
                WeakPoint = detail.WeakPoint,
                OtherInfo = detail.OtherInfo
            };

            return View(viewModel);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Save(EnemyDetailViewModel model)
        {
            if (ModelState.IsValid)
            {
                var detailEntity = new EnemyDetail
                {
                    Id = model.Id,
                    EnemyId = model.EnemyId,
                    Achievement = model.Achievement,
                    MatchResult = model.MatchResult,
                    VideoContent = model.VideoContent,
                    WeakPoint = model.WeakPoint,
                    OtherInfo = model.OtherInfo
                };

                _enemyDetailModel.SaveDetail(detailEntity);

                return RedirectToAction("Index", "Search");
            }

            return RedirectToAction("Manage", new { enemyId = model.EnemyId });
        }
    }
}