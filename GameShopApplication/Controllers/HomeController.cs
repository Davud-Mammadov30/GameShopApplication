using GameShopApplication.Contexts;
using GameShopApplication.ViewModels.GameViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Diagnostics;

namespace GameShopApplication.Controllers
{
    public class HomeController(AppDbContext _context) : Controller
    {
        public async Task<IActionResult> IndexAsync()
        {
            var games = await _context.Games.Select(x => new GameGetVM()
            {
                Id = x.Id,
                Name = x.Name,
                Price = x.Price,
                ImagePath = x.ImagePath,
                ReleaseDate = x.ReleaseDate,
                GenreName = x.Genre.Name,
                PublisherName = x.Publisher.Name
            }).ToListAsync();
            return View(games);
        }
    }
}
