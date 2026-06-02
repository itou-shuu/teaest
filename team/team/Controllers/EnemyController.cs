using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using team.Data;
using team.Models;
using team.Entities;

namespace team.Controllers
{
    [Authorize(AuthenticationSchemes = "MyCookieAuth")]
    public class EnemyController : Controller
    {
        private readonly EnemyModel _enemyModel;

        public EnemyController(ApplicationDbContext context)
        {
            _enemyModel = new EnemyModel(context);
        }

        private int LoginUserId
        {
            get
            {
                var userIdClaim = User.FindFirstValue(ClaimTypes.NameIdentifier);
                return int.TryParse(userIdClaim, out var id) ? id : 0;
            }
        }

        [HttpGet]
        public IActionResult Index()
        {
            var enemies = _enemyModel.GetMyEnemies(LoginUserId, "");

            var viewModel = enemies.Select(e => new EnemyDisplayItem
            {
                Id = e.Id,
                TeamName = e.TeamName,
                Record = e.Record
            }).ToList();

            return View(viewModel);
        }

        [HttpGet]
        public IActionResult Create()
        {
            return View(new EnemyCreateInputModel());
        }


        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(EnemyCreateInputModel viewModel)
        {
            if (!ModelState.IsValid)
            {
                return View(viewModel);
            }

            var enemyEntity = new Enemy
            {
                UserId = LoginUserId,
                Name = viewModel.Name ?? string.Empty,
                TeamName = viewModel.TeamName,
                AlphabetName = viewModel.AlphabetName,
                Record = viewModel.Record,
                Memo = viewModel.Memo
            };

            _enemyModel.Upsert(enemyEntity);

            return RedirectToAction("Index");
        }

        [HttpGet]
        public IActionResult Edit(int id)
        {
            var enemy = _enemyModel.GetByIdWithSecurity(id, LoginUserId);
            if (enemy == null)
            {
                return Forbid();
            }

            var viewModel = new EnemyEditViewModel
            {
                Id = enemy.Id,
                Name = enemy.Name,
                TeamName = enemy.TeamName,
                AlphabetName = enemy.AlphabetName,
                Record = enemy.Record,
                Memo = enemy.Memo
            };

            return View(viewModel);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(EnemyEditViewModel viewModel)
        {
            if (!ModelState.IsValid)
            {
                return View(viewModel);
            }

            var enemyEntity = new Enemy
            {
                Id = viewModel.Id,
                UserId = LoginUserId,
                Name = viewModel.Name ?? string.Empty,
                TeamName = viewModel.TeamName,
                AlphabetName = viewModel.AlphabetName,
                Record = viewModel.Record,
                Memo = viewModel.Memo
            };

            _enemyModel.Upsert(enemyEntity);

            return RedirectToAction("Index");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Delete(int id)
        {
            _enemyModel.DeleteIfOwner(id, LoginUserId);
            return RedirectToAction("Index");
        }
    }
}