using Microsoft.AspNetCore.Mvc;
using team.Data;
using team.Models;
using team.Entities;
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
            var accountModel = new team.Models.AccountModel(_context);

            var users = accountModel.GetAllUsers();
            var rawUsers = _context.Accounts.ToList();
            var viewModel = rawUsers.Select(u => new UserListViewModel
            {
                Id = u.Id,
                ID = u.Id,
                UserId = u.Id,
                UserName = u.Email
            }).ToList();

            return View(viewModel);
        }

        [HttpGet]
        public IActionResult Delete(int id)
        {
            var user = _context.Accounts.FirstOrDefault(u => u.Id == id);

            if (user != null)
            {
                _context.Accounts.Remove(user);
                _context.SaveChanges(); 
            }

            return RedirectToAction("Index");
        }
    }
}