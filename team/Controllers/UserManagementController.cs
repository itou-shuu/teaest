// 変更対象のファイル：Controllers/UserManagementController.cs
using Microsoft.AspNetCore.Mvc;
using team.Data;
using team.Models;
using team.Entities; // Accountクラスが存在するネームスペース（必要に応じて調整してください）
using System.Linq;
using Microsoft.AspNetCore.Authorization;

namespace team.Controllers
{
    [Authorize(AuthenticationSchemes = "MyCookieAuth")]
    public class UserManagementController : Controller
    {
        private readonly ApplicationDbContext _context;

        public UserManagementController(ApplicationDbContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            var rawUsers = Account.GetAllUsers(_context);

            var viewModel = new UserManagementIndexViewModel();

            viewModel.Users = rawUsers.Select(u => new UserListDisplayItem
            {
                Id = u.Id,    
                ID = u.Id,
                UserId = u.Id,
                UserName = u.Email
            }).ToList();

            return View(viewModel);
        }
    }
}