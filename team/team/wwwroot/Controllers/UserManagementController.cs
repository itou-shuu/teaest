using Microsoft.AspNetCore.Mvc;
using team.Models;
using System.Linq;
using team.wwwroot.Data;

namespace team.Controllers
{
    public class UserManagementController : Controller
    {
        private readonly ApplicationDbContext _context;

        public UserManagementController(ApplicationDbContext context)
        {
            _context = context;
        }

        // ユーザー一覧を表示する
        public IActionResult Index()
        {
            
            var users = _context.Accounts.ToList();
            return View(users);
        }

       
    }
}