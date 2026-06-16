using GameShopApplication.Contexts;
using GameShopApplication.Models;
using GameShopApplication.ViewModels.GenreViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Threading.Tasks;

namespace GameShopApplication.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class GenreController : Controller
    {
        private readonly AppDbContext _context;
        private readonly IWebHostEnvironment _environment;
        private readonly string _folderPath;
        public GenreController(AppDbContext context, IWebHostEnvironment environment)
        {
            _context = context;
            _environment = environment;
            _folderPath = Path.Combine(_environment.WebRootPath, "img");
        }
        public async Task<IActionResult> Index()
        {
            var genres = await _context.Genres.Select(x => new GenreGetVM()
            {
                Id = x.Id,
                Name = x.Name
            }).ToListAsync();
            return View(genres);
        }
        public IActionResult Create()
        {
            return View();
        }
        [HttpPost]
        public async Task<IActionResult> Create(GenreCreateVM vm)
        {
            if (!ModelState.IsValid)
            {
                return View(vm);
            }

            Genre genre = new()
            {
                Name = vm.Name
            };
            await _context.Genres.AddAsync(genre);
            await _context.SaveChangesAsync();
            return RedirectToAction("Index");
        }
        public async Task<IActionResult> Delete(int id)
        {
            var genre = await _context.Genres.FindAsync(id);
            if (genre == null)
            {
                return NotFound();
            }
            _context.Genres.Remove(genre);
            await _context.SaveChangesAsync();
            return RedirectToAction("Index");
        }

        public async Task<IActionResult> Update(int id)
        {
            var genre = await _context.Genres.FindAsync(id);
            if (genre == null)
            {
                return NotFound();
            }
            GenreUpdateVM vm = new()
            {
                Id = genre.Id,
                Name = genre.Name
            };
            return View(vm);
        }

        [HttpPost]
        public async Task<IActionResult> Update(GenreUpdateVM vm)
        {
            if (!ModelState.IsValid)
            {
                return View(vm);
            }
            var isexistgenre = await _context.Genres.FindAsync(vm.Id);
            if (isexistgenre == null)
            {
                return BadRequest();
            }
            isexistgenre.Name = vm.Name;
            _context.Genres.Update(isexistgenre);
            await _context.SaveChangesAsync();
            return RedirectToAction("Index");
        }
    }
}
