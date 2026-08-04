using GameShopApplication.Contexts;
using GameShopApplication.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace GameShopApplication.Controllers
{
    [Authorize]
    public class PurchaseController : Controller
    {
        private readonly AppDbContext _context;
        private readonly UserManager<AppUser> _userManager;
        public PurchaseController(AppDbContext context, UserManager<AppUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }


        public async Task<IActionResult> Buy(int id)
        {

            var user = await _userManager.GetUserAsync(User);


            var game = await _context.Games
                .FirstOrDefaultAsync(x => x.Id == id);


            if (game == null)
                return NotFound();



            // prevent duplicate purchase

            bool alreadyOwned = await _context.UserGames
                .AnyAsync(x =>
                    x.AppUserId == user.Id &&
                    x.GameId == id);


            if (alreadyOwned)
            {
                TempData["Error"] = "You already own this game";
                return RedirectToAction("Index", "Home");
            }



            if (user.Balance < game.Price)
            {
                TempData["Error"] = "Not enough balance";
                return RedirectToAction("Index", "Home");
            }



            // decrease balance

            user.Balance -= game.Price;



            // add to library

            UserGame userGame = new UserGame()
            {
                AppUserId = user.Id,
                GameId = game.Id,
                PurchasedAt = DateTime.Now
            };


            await _context.UserGames.AddAsync(userGame);


            await _userManager.UpdateAsync(user);


            await _context.SaveChangesAsync();



            return RedirectToAction("Index", "Library");

        }
    }
}
