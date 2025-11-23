using Cinema_task.DataAccess;
using Cinema_task.Models;
using Cinema_task.Repository;
using Cinema_task.Repository.IRepository;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

using System.Threading.Tasks;

namespace Cinema_task.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = $"{SD.SUPER_ADMIN_ROLE},{SD.ADMIN_ROLE},{SD.EMPLOYEE_ROLE}")]
    public class CategoryController : Controller
    {
        // private ApplicationDbContext _context = new();
        private IRepository<Category> _CategoryRepository;
        public CategoryController(IRepository<Category> CategoryRepository)
        {
            _CategoryRepository = CategoryRepository;
        }
        public async Task<IActionResult> Index(CancellationToken cancellationToken)
        {
            var categories = await _CategoryRepository.GetAsync(tracked: false, cancellationToken: cancellationToken);
            return View(categories.AsEnumerable());

        }
        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }
        [HttpPost]
        public async Task<IActionResult> Create(Category category, IFormFile file, CancellationToken cancellationToken)
        {
            if (file is not null && file.Length > 0)
            {
                var fileName = Guid.NewGuid().ToString() + Path.GetExtension(file.FileName);
                var filePath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot//Images", fileName);

              

                using (var stream = System.IO.File.Create(filePath))
                {
                    file.CopyTo(stream);
                }

            
            }


            await _CategoryRepository.CreateAsync(category, cancellationToken);

            await _CategoryRepository.commitAsync(cancellationToken);
            return RedirectToAction(nameof(Index));
        }
        [HttpGet]
        [Authorize(Roles = $"{SD.SUPER_ADMIN_ROLE},{SD.ADMIN_ROLE}")]
        public async Task<IActionResult> Edit(int id, CancellationToken cancellationToken)
        {
            var category = await _CategoryRepository.GetoneAsync(e => e.Id == id, cancellationToken: cancellationToken);

            if (category is null)
                return RedirectToAction("NotFoundPage", "Home");

            return View(category);
        }

        [HttpPost]
        [Authorize(Roles = $"{SD.SUPER_ADMIN_ROLE},{SD.ADMIN_ROLE}")]
        public async Task<IActionResult> Edit(Category category, CancellationToken cancellationToken)
        {
            _CategoryRepository.Update(category);
            await _CategoryRepository.commitAsync(cancellationToken);

            return RedirectToAction(nameof(Index));
        }
        [Authorize(Roles = $"{SD.SUPER_ADMIN_ROLE},{SD.ADMIN_ROLE}")]
        public async Task<IActionResult> Delete(int id, CancellationToken cancellationToken)
        {
            var category = await _CategoryRepository.GetoneAsync(e => e.Id == id, cancellationToken: cancellationToken);

            if (category is null)
                return RedirectToAction("NotFoundPage", "Home");

            _CategoryRepository.Delete(category);
            await _CategoryRepository.commitAsync(cancellationToken);

            return RedirectToAction(nameof(Index));
        }
    }
}