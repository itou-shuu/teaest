using Microsoft.AspNetCore.Http; // セッションを使うために必要
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using team.Data;
using team.Models;

namespace team.Controllers
{
    public class EnemyController : Controller
    {
        private readonly ApplicationDbContext _context;

        public EnemyController(ApplicationDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Create(Enemy model)
        {
            // 1. セッションからログイン中のユーザーIDを取り出す
            int? loginId = HttpContext.Session.GetInt32("LoginUserId");

            if (loginId == null)
            {
                // ログインしていなければログイン画面へ
                return RedirectToAction("Login", "Account");
            }

            // 2. モデルに「誰が登録したか」のIDをセットする
            model.UserId = loginId.Value;

            if (ModelState.IsValid)
            {
                _context.Enemies.Add(model);
                _context.SaveChanges();
                return RedirectToAction("Index", "Search");
            }
            return View(model);
        }

        [HttpGet]
        public IActionResult Edit(int id)
        {
            var enemy = _context.Enemies.Find(id);
            if (enemy == null) return NotFound();

            // 他人のデータを編集できないようにする
            int? loginId = HttpContext.Session.GetInt32("LoginUserId");
            if (enemy.UserId != loginId) return Forbid();

            return View(enemy);
        }

        [HttpPost]
        public IActionResult Edit(Enemy model)
        {
            
            int? loginId = HttpContext.Session.GetInt32("LoginUserId");
            if (loginId == null) return RedirectToAction("Login", "Account");

            model.UserId = loginId.Value;

            if (ModelState.IsValid)
            {
                _context.Enemies.Update(model);
                _context.SaveChanges();
                return RedirectToAction("Index", "Search");
            }
            return View(model);
        }

        [HttpPost]
        public IActionResult Delete(int id)
        {
            var enemy = _context.Enemies.Find(id);
            int? loginId = HttpContext.Session.GetInt32("LoginUserId");

            // 自分のデータのみ削除可能にする
            if (enemy != null && enemy.UserId == loginId)
            {
                _context.Enemies.Remove(enemy);
                _context.SaveChanges();
            }
            return RedirectToAction("Index", "Search");
        }
        // 一覧表示
        [HttpGet]
        public IActionResult Index()
        {
            int? loginId = HttpContext.Session.GetInt32("LoginUserId");
            if (loginId == null) return RedirectToAction("Login", "Account");

            
            var enemies = _context.Enemies
                                  .Where(e => e.UserId == loginId.Value)
                                  .ToList();

            return View(enemies);
        }

        [HttpGet]
        public IActionResult Details(int id)
        {
           
            var enemy = _context.Enemies.Find(id);
            if (enemy == null) return NotFound();
            ViewBag.EnemyName = enemy.TeamName;

            
            var detail = _context.EnemyDetails.FirstOrDefault(d => d.EnemyId == id);
            if (detail == null)
            {
                detail = new EnemyDetail { EnemyId = id };
            }

            return View("/Views/Enemy/Details.cshtml", detail);
        }

        [HttpPost]
        public IActionResult Save(EnemyDetail model)
        {
            int? loginId = HttpContext.Session.GetInt32("LoginUserId");
            if (loginId == null) return RedirectToAction("Login", "Account");

            
            var existingDetail = _context.EnemyDetails
                                .AsNoTracking()
                                .FirstOrDefault(d => d.EnemyId == model.EnemyId);

            if (existingDetail == null)
            {
                model.Id = 0;
                _context.EnemyDetails.Add(model);
            }
            else
            {
                model.Id = existingDetail.Id;
                _context.EnemyDetails.Update(model);
            }

            _context.SaveChanges();
            return RedirectToAction("Index");
        }
    }
}