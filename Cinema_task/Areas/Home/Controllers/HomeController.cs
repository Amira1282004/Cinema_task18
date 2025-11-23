using Cinema_task.DataAccess;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Diagnostics;

namespace Cinema_task.Areas.Home.Controllers
{
    [Area("Home")]
    public class HomeController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly ILogger<HomeController> _logger;

        public HomeController(ApplicationDbContext context, ILogger<HomeController> logger)
        {
            _context = context;
            _logger = logger;
        }

        public IActionResult Index(FilterVM FilterVM)
        {
            var Movie = _context.Movies.AsQueryable();
            var Categories = _context.Categories.AsQueryable();

            Movie = Movie.Include(e => e.Category);

            if (FilterVM.MovieName is not null)
            {
                Movie = Movie.Where(e => e.Name.Contains(FilterVM.MovieName));
            }

            if (FilterVM.CategoryId > 0)
            {
                Movie = Movie.Where(e => e.CategoryId == FilterVM.CategoryId);
            }

            ViewBag.Categories = _context.Categories.ToList();

            return View(Movie.ToList());
        }
        public async Task<IActionResult> Item(int id)
        {
            var product = await _context.Movies.Include(e => e.Category).FirstOrDefaultAsync(e => e.Id == id);

            if (product is null) return NotFound();

            var relatedProduct = _context.Movies.Include(e => e.Category).Where(e => e.Name.Contains(product.Name) && e.Id != product.Id).Skip(0).Take(4);

            ViewBag.relatedProduct = relatedProduct;

            return View(product);
        }

        public IActionResult Privacy()
        {
            return View();
        }




        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
