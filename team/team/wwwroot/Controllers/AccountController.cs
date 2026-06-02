using Microsoft.AspNetCore.Mvc;
using team.Models;
using System.Linq;
using Microsoft.AspNetCore.Http;
using team.wwwroot.Data; // セッションを使うために必要

namespace team.Controllers
{
    public class AccountController : Controller
    {
        private readonly ApplicationDbContext _context;

        public AccountController(ApplicationDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public IActionResult Login()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Login(Account model)
        {
            var user = _context.Accounts.FirstOrDefault(u => u.Email == model.Email && u.Password == model.Password);

            if (user != null)
            {
               
                HttpContext.Session.SetInt32("LoginUserId", user.Id);

                // ログイン後は直接「対戦相手一覧」へ飛ばす
                return RedirectToAction("Index", "Search");
            }

            ViewBag.Error = "メールアドレスまたはパスワードが違います。";
            return View(model);
        }

        [HttpGet]
        public IActionResult Register()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Register(Account model)
        {
            if (ModelState.IsValid)
            {
                _context.Accounts.Add(model);
                _context.SaveChanges();
                return RedirectToAction("Login");
            }
            return View(model);
        }

        // ログアウト機能
        public IActionResult Logout()
        {
            HttpContext.Session.Clear(); // セッションを空にする
            return RedirectToAction("Login");
        }
    }
}