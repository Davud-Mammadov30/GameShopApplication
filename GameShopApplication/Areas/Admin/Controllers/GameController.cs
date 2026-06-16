using GameShopApplication.Contexts;
using GameShopApplication.Helpers;
using GameShopApplication.Models;
using GameShopApplication.ViewModels.GameViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using System.Threading.Tasks;

namespace GameShopApplication.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class GameController : Controller
    {
        private readonly AppDbContext _context;
        private readonly IWebHostEnvironment _environment;
        private readonly string _folderPath;
        public GameController(AppDbContext context, IWebHostEnvironment environment)
        {
            _context = context;
            _environment = environment;
            _folderPath = Path.Combine(_environment.WebRootPath, "img");
        }
        public async Task<IActionResult> Index()
        {
            var games = await _context.Games.Select(x => new GameGetVM()
            {
                Id = x.Id,
                Name = x.Name,
                Price = x.Price,
                ImagePath = x.ImagePath,
                ReleaseDate = x.ReleaseDate,
                GenreName = x.Genre.Name,
                PublisherName = x.Publisher.Name,
                PublisherId = x.PublisherId,
                GenreId = x.GenreId
            }).ToListAsync();
            return View(games);
        }
        public async Task<IActionResult> Create()
        {
            await _SendGenresWithViewBag();
            await _SendPublishersWithViewBag();
            return View();
        }
        [HttpPost]
        public async Task<IActionResult> Create(GameCreateVM vm)
        {
            if (!ModelState.IsValid)
            {
                await _SendGenresWithViewBag();
                await _SendPublishersWithViewBag();
                return View(vm);
            }
            var genres = await _context.Genres.AnyAsync(x => x.Id == vm.GenreId);
            if (!genres)
            {
                ModelState.AddModelError("GenreId", "This Genre do not exist!");
                await _SendGenresWithViewBag();
                await _SendPublishersWithViewBag();
                return View(vm);
            }
            var publishers = await _context.Publishers.AnyAsync(x => x.Id == vm.PublisherId);
            if (!publishers)
            {
                ModelState.AddModelError("PublisherId", "This Publisher do not exist!");
                await _SendGenresWithViewBag();
                await _SendPublishersWithViewBag();
                return View(vm);
            }
            if(!vm.Image.CheckType("image")) 
            {
                ModelState.AddModelError("image", "Please select image type file!");
                await _SendGenresWithViewBag();
                await _SendPublishersWithViewBag();
                return View(vm);
            }
            if(!vm.Image.CheckSize(2))
            {
                ModelState.AddModelError("image", "Please select image max 2 mb");
                await _SendGenresWithViewBag();
                await _SendPublishersWithViewBag();
                return View(vm);
            }
            string uniqueImagePath = await vm.Image.FileUploadAsync(_folderPath);
            Game game = new Game()
            {
                Name = vm.Name,
                Price = vm.Price,
                ReleaseDate = vm.ReleaseDate,
                ImagePath = uniqueImagePath,
                GenreId = vm.GenreId,
                PublisherId = vm.PublisherId
            };
            await _context.Games.AddAsync(game);
            await _context.SaveChangesAsync();
            return RedirectToAction("Index");
        }
        public async Task<IActionResult> Delete(int id)
        {
            var game = await _context.Games.FindAsync(id);
            if (game == null)
            {
                return NotFound();
            }
            _context.Games.Remove(game);
            await _context.SaveChangesAsync();
            string deletedImagePath = Path.Combine(_folderPath, game.ImagePath);
            ExtensionMethods.DeleteFile(deletedImagePath);
            return RedirectToAction("Index");
            
        }
        public async Task<IActionResult> Update(int id)
        {
            var game  = await _context.Games.FindAsync(id);
            if (game == null)
            {
                return NotFound();
            }
            GameUpdateVM vm = new()
            {
                Id = game.Id,
                Name = game.Name,
                ReleaseDate = game.ReleaseDate,
                Price = game.Price,
                GenreId = game.GenreId,
                PublisherId = game.PublisherId
            };
            await _SendGenresWithViewBag();
            await _SendPublishersWithViewBag();
            return View(vm);
        }

        [HttpPost]
        public async Task<IActionResult> Update(GameUpdateVM vm)
        {
            if (!ModelState.IsValid)
            {
                await _SendGenresWithViewBag();
                await _SendPublishersWithViewBag();
                return View(vm);
            }
            var genres = await _context.Genres.AnyAsync(x => x.Id == vm.GenreId);
            if (!genres)
            {
                ModelState.AddModelError("GenreId", "This Genre do not exist!");
                await _SendGenresWithViewBag();
                await _SendPublishersWithViewBag();
                return View(vm);
            }
            var publishers = await _context.Publishers.AnyAsync(x => x.Id == vm.PublisherId);
            if (!publishers)
            {
                ModelState.AddModelError("PublisherId", "This Publisher do not exist!");
                await _SendGenresWithViewBag();
                await _SendPublishersWithViewBag();
                return View(vm);
            }
            if (!vm.Image?.CheckType("image")??false)
            {
                ModelState.AddModelError("image", "Please select image type file!");
                await _SendGenresWithViewBag();
                await _SendPublishersWithViewBag();
                return View(vm);
            }
            if (!vm.Image?.CheckSize(2)??false)
            {
                ModelState.AddModelError("image", "Please select image max 2 mb");
                await _SendGenresWithViewBag();
                await _SendPublishersWithViewBag();
                return View(vm);
            }
            var isexistgame = await _context.Games.FindAsync(vm.Id);
            if (isexistgame == null)
            {
                return BadRequest();
            }
            isexistgame.Name = vm.Name;
            isexistgame.Price = vm.Price;
            isexistgame.GenreId = vm.GenreId;
            isexistgame.PublisherId = vm.PublisherId;
            isexistgame.ReleaseDate = vm.ReleaseDate;
            if(vm.Image is { })
            {
                string newImagePath = await vm.Image.FileUploadAsync(_folderPath);
                string oldImagePath = Path.Combine(_folderPath, isexistgame.ImagePath);
                ExtensionMethods.DeleteFile(oldImagePath);
                isexistgame.ImagePath = newImagePath;
            }
            _context.Games.Update(isexistgame);
            await _context.SaveChangesAsync();
            return RedirectToAction("Index");   
        }

        private async Task _SendPublishersWithViewBag()
        {
            var publishers = await _context.Publishers.Select(x => new SelectListItem()
            {
                Text = x.Name,
                Value = x.Id.ToString()
            }).ToListAsync();
            ViewBag.Publishers = publishers;
        }

        private async Task _SendGenresWithViewBag()
        {
            var genres = await _context.Genres.Select(x => new SelectListItem()
            {
                Value = x.Id.ToString(),
                Text = x.Name
            }).ToListAsync();
            ViewBag.Genres = genres;
        }
    }
}
