using GameShopApplication.Contexts;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace GameShopApplication.Controllers
{
    public class GameDetailController(AppDbContext _context) : Controller
    {
        

        public async Task<IActionResult> Details(int id)
        {
            var gameDetail = await _context.GameDetails
                .Include(x => x.Game)
                .ThenInclude(x => x.Genre)
                .Include(x => x.Game)
                .ThenInclude(x => x.Publisher)
                .FirstOrDefaultAsync(x => x.GameId == id);


            if (gameDetail == null)
                return NotFound();


            return View(gameDetail);
        }
    }
}
