using GameShopApplication.Contexts;
using GameShopApplication.Models;
using GameShopApplication.ViewModels.GameDetailViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using System.Threading.Tasks;

namespace GameShopApplication.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class GameDetailController : Controller
    {
        private readonly AppDbContext _context;
        private readonly IWebHostEnvironment _environment;
        private readonly string _folderPath;
        public GameDetailController(AppDbContext context, IWebHostEnvironment environment)
        {
            _context = context;
            _environment = environment;
            _folderPath = Path.Combine(_environment.WebRootPath, "img");
        }
        public async Task<IActionResult> Index()
        {
            var gamedetails = await _context.GameDetails.Select(x => new GameDetailGetVM()
            {
                Id = x.Id,
                Overview = x.Overview,
                MinimumRequirements = x.MinimumRequirements,
                RecommendedRequirements = x.RecommendedRequirements,
                Tutorial = x.Tutorial,
                GameId = x.GameId,
                GameName = x.Game.Name
            }).ToListAsync();
            return View(gamedetails);
        }

        public async Task<IActionResult> Create()
        {
            await _SendGamesWithViewBag();
            return View();
        }
        [HttpPost]
        public async Task<IActionResult> Create(GameDetailCreateVM model)
        {
            if (!ModelState.IsValid)
            {
                await _SendGamesWithViewBag();
                return View(model);
            }
            GameDetail gamedetail = new GameDetail()
            {
                Overview = model.Overview,
                MinimumRequirements = model.MinimumRequirements,
                RecommendedRequirements = model.RecommendedRequirements,
                Tutorial = model.Tutorial,
                GameId = model.GameId
            };
            await _context.GameDetails.AddAsync(gamedetail);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Delete(int id)
        {
            var gamedetail = await _context.GameDetails.FindAsync(id);
            if (gamedetail == null)
            {
                return NotFound();
            }
            _context.GameDetails.Remove(gamedetail);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
        public async Task<IActionResult> Update(int id)
        {
            var gamedetail = await _context.GameDetails.FindAsync(id);
            if (gamedetail == null)
            {
                return NotFound();
            }
            GameDetailUpdateVM vm = new GameDetailUpdateVM()
            {
                Id = gamedetail.Id,
                Overview = gamedetail.Overview,
                MinimumRequirements = gamedetail.MinimumRequirements,
                RecommendedRequirements = gamedetail.RecommendedRequirements,
                Tutorial = gamedetail.Tutorial,
                GameId = gamedetail.GameId
            };
            await _SendGamesWithViewBag();
            return View(vm);
        }
        [HttpPost]
        public async Task<IActionResult> Update(GameDetailUpdateVM model)
        {
            if (!ModelState.IsValid)
            {
                await _SendGamesWithViewBag();
                return View(model);
            }
            var gamedetail = await _context.GameDetails.FindAsync(model.Id);
            if (gamedetail == null)
            {
                return NotFound();
            }
            gamedetail.Overview = model.Overview;
            gamedetail.MinimumRequirements = model.MinimumRequirements;
            gamedetail.RecommendedRequirements = model.RecommendedRequirements;
            gamedetail.Tutorial = model.Tutorial;
            gamedetail.GameId = model.GameId;
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private async Task _SendGamesWithViewBag()
        {
            var games = await _context.Games.Select(x => new SelectListItem
            {
                Text = x.Name,
                Value = x.Id.ToString()
            }).ToListAsync();
            ViewBag.Games = games;
        }
        
    }
}
