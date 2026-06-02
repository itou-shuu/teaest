using Microsoft.AspNetCore.Mvc;
using team.Models;
using System.Linq;
using Microsoft.AspNetCore.Http;
using team.wwwroot.Data; // セッション（GetInt32）を使うために必要

namespace team.Controllers
{
    public class SearchController : Controller
    {
        private readonly ApplicationDbContext _context;

        public SearchController(ApplicationDbContext context)
        {
            _context = context;
        }

        public IActionResult Index(string searchString)
        {
            // セッションからログイン中のユーザーIDを取り出す
            int? userId = HttpContext.Session.GetInt32("LoginUserId");

        
            if (userId == null)
            {
                return RedirectToAction("Login", "Account");
            }

         
            var enemies = _context.Enemies.Where(e => e.UserId == userId.Value);

            if (!string.IsNullOrEmpty(searchString))
            {
                enemies = enemies.Where(s => s.TeamName.Contains(searchString));
            }

            return View(enemies.ToList());
        }
    }
}