using GameShopApplication.Contexts;
using GameShopApplication.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace GameShopApplication.Controllers
{
    public class LibraryController(AppDbContext _context, UserManager<AppUser> _userManager) : Controller
    {
        public async Task<IActionResult> Index()
        {

            var user = await _userManager.GetUserAsync(User);



            var games =
            await _context.UserGames
            .Include(x => x.Game)
            .ThenInclude(x => x.Genre)
            .Include(x => x.Game)
            .ThenInclude(x => x.Publisher)
            .Where(x => x.AppUserId == user.Id)
            .ToListAsync();



            return View(games);

        }

    }
}
