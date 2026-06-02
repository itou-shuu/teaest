using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using team.Data;
using team.Models;
using team.Entities;

namespace team.Controllers
{
    [Authorize(AuthenticationSchemes = "MyCookieAuth")]
    public class SearchController : Controller
    {
        private readonly EnemyModel _enemyModel;

        public SearchController(ApplicationDbContext context)
        {
            _enemyModel = new EnemyModel(context);
        }

        private int LoginUserId => int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

        [HttpGet]
        public IActionResult Index(string searchString = "")
        {

            var rawResults = _enemyModel.GetMyEnemies(LoginUserId, searchString);

            var viewModel = rawResults.Select(e => new SearchItemViewModel
            {
                Id = e.Id,
                Name = e.Name,
                TeamName = e.TeamName,
                AlphabetName = e.AlphabetName,
                Record = e.Record,
                Memo = e.Memo
            }).ToList();

            return View(viewModel);
        }
    }
}