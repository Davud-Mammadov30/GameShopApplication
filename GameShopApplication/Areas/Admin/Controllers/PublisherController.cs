using GameShopApplication.Contexts;
using GameShopApplication.Models;
using GameShopApplication.ViewModels.GenreViewModels;
using GameShopApplication.ViewModels.PublisherViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace GameShopApplication.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class PublisherController : Controller
    {
        private readonly AppDbContext _context;
        private readonly IWebHostEnvironment _environment;
        private readonly string _folderPath;
        public PublisherController(AppDbContext context, IWebHostEnvironment environment)
        {
            _context = context;
            _environment = environment;
            _folderPath = Path.Combine(_environment.WebRootPath, "img");
        }
        public async Task<IActionResult> Index()
        {
            var publishers = await _context.Publishers.Select(x => new PublisherGetVM()
            {
                Id = x.Id,
                Name = x.Name
            }).ToListAsync();
            return View(publishers);
        }
        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Create(PublisherCreateVM vm)
        {
            if (!ModelState.IsValid)
            {
                return View(vm);
            }

            Publisher publisher = new()
            {
                Name = vm.Name
            };
            await _context.Publishers.AddAsync(publisher);
            await _context.SaveChangesAsync();
            return RedirectToAction("Index");
        }
        public async Task<IActionResult> Delete(int id)
        {
            var publishers = await _context.Publishers.FindAsync(id);
            if (publishers == null)
            {
                return NotFound();
            }
            _context.Publishers.Remove(publishers);
            await _context.SaveChangesAsync();
            return RedirectToAction("Index");
        }
        public async Task<IActionResult> Update(int id)
        {
            var publisher = await _context.Publishers.FindAsync(id);
            if (publisher == null)
            {
                return NotFound();
            }
            PublisherUpdateVM vm = new()
            {
                Id = publisher.Id,
                Name = publisher.Name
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
            var isexistpublisher = await _context.Publishers.FindAsync(vm.Id);
            if (isexistpublisher == null)
            {
                return BadRequest();
            }
            isexistpublisher.Name = vm.Name;
            _context.Publishers.Update(isexistpublisher);
            await _context.SaveChangesAsync();
            return RedirectToAction("Index");
        }
    }
}
