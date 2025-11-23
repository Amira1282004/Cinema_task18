using Cinema_task.Models;
using Cinema_task.Repository;
using Cinema_task.Repository.IRepository;
using Cinema_task.View_Model;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace Cinema_task.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = $"{SD.SUPER_ADMIN_ROLE},{SD.ADMIN_ROLE},{SD.EMPLOYEE_ROLE}")]

    public class MovieController : Controller
    {
        private readonly IRepository<Category> _CategoryRepository;
        private readonly IRepository<Cinema> _CinemaRepository;
        private readonly IRepository<Movie> _MovieRepository;
        public readonly IMovieImgRepository _MovieImgRepository;

        public MovieController(
            IRepository<Category> categoryRepository,
            IRepository<Cinema> cinemaRepository,
            IRepository<Movie> movieRepository,
            IMovieImgRepository movieImgRepository)
        {
            _CategoryRepository = categoryRepository;
            _CinemaRepository = cinemaRepository;
            _MovieRepository = movieRepository;
            _MovieImgRepository = movieImgRepository;
        }

        public async Task<IActionResult> Index(CancellationToken cancellationToken)
        {
            var movies = await _MovieRepository.GetAsync(tracked: false, cancellationToken: cancellationToken);

            var vm = movies.Select(e => new Movie
            {
                Id = e.Id,
                Description = e.Description,
                Name = e.Name,
                Price = e.Price,
                Status = e.Status,
                CategoryName = e.Category?.Name,
                CinemaName = e.Cinema?.Name
            });

            return View(vm);
        }

        [HttpGet]
        public async Task<IActionResult> Create(CancellationToken cancellationToken)
        {
            var cinemas = await _CinemaRepository.GetAsync(cancellationToken: cancellationToken);
            var categories = await _CategoryRepository.GetAsync(cancellationToken: cancellationToken);

            return View(new MovieCreateVM
            {
                Categories = categories,
                Cinemas = cinemas
            });
        }

        [HttpPost]
        public async Task<IActionResult> Create(Movie movie, IFormFile MainImg, List<IFormFile> Subimgs, CancellationToken cancellationToken)
        {
            if (MainImg is not null && MainImg.Length > 0)
            {
                var fileName = Guid.NewGuid().ToString() + Path.GetExtension(MainImg.FileName);
                var filePath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "Images", fileName);

                using (var stream = System.IO.File.Create(filePath))
                    await MainImg.CopyToAsync(stream, cancellationToken);

                movie.MainImg = fileName;
            }

            var movieCreated = await _MovieRepository.CreateAsync(movie, cancellationToken);
            await _MovieRepository.commitAsync(cancellationToken);

            if (Subimgs is not null && Subimgs.Count > 0)
            {
                foreach (var item in Subimgs)
                {
                    var fileName = Guid.NewGuid().ToString() + Path.GetExtension(item.FileName);
                    var filePath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "Images", "Movie_Subimg", fileName);

                    using (var stream = System.IO.File.Create(filePath))
                        await item.CopyToAsync(stream, cancellationToken);

                    await _MovieImgRepository.CreateAsync(new MovieSubImages
                    {
                        SubImage = fileName,
                        MovieId = movieCreated.Id
                    }, cancellationToken);
                }
                await _MovieImgRepository.commitAsync(cancellationToken);
            }

            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        [Authorize(Roles = $"{SD.SUPER_ADMIN_ROLE},{SD.ADMIN_ROLE}")]
        public async Task<IActionResult> Edit(int id, CancellationToken cancellationToken)
        {
            var movie = await _MovieRepository.GetoneAsync(e => e.Id == id, cancellationToken: cancellationToken);
            if (movie is null)
                return RedirectToAction("NotFoundPage", "Home");

            ViewBag.Categories = new SelectList(
                await _CategoryRepository.GetAsync(cancellationToken: cancellationToken), "Id", "Name", movie.CategoryId);

            ViewBag.Cinemas = new SelectList(
                await _CinemaRepository.GetAsync(cancellationToken: cancellationToken), "Id", "Name", movie.CinemaId);

            return View(new MovieCreateVM
            {
                Movie = movie,
                Categories = await _CategoryRepository.GetAsync(cancellationToken: cancellationToken),
                Cinemas = await _CinemaRepository.GetAsync(cancellationToken: cancellationToken),
                MovieSubImage = await _MovieImgRepository.GetAsync(e => e.MovieId == id, cancellationToken: cancellationToken)
            });
        }

        [HttpPost]
        [Authorize(Roles = $"{SD.SUPER_ADMIN_ROLE},{SD.ADMIN_ROLE}")]
        public async Task<IActionResult> Edit(Movie movie, IFormFile? file, CancellationToken cancellationToken)
        {
            var movieInDB = await _MovieRepository.GetoneAsync(e => e.Id == movie.Id, cancellationToken: cancellationToken);
            if (movieInDB is null)
                return RedirectToAction("NotFoundPage", "Home");

            if (file is not null && file.Length > 0)
            {
                var fileName = Guid.NewGuid().ToString() + Path.GetExtension(file.FileName);
                var filePath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "Images", fileName);

                using (var stream = System.IO.File.Create(filePath))
                    await file.CopyToAsync(stream, cancellationToken);

                movie.MainImg = fileName;
            }
            else
            {
                movie.MainImg = movieInDB.MainImg;
            }

            _MovieRepository.Update(movie);
            await _MovieRepository.commitAsync(cancellationToken);

            return RedirectToAction(nameof(Index));
        }

        [Authorize(Roles = $"{SD.SUPER_ADMIN_ROLE},{SD.ADMIN_ROLE}")]
        public async Task<IActionResult> Delete(int id, CancellationToken cancellationToken)
        {
            var movie = await _MovieRepository.GetoneAsync(e => e.Id == id, cancellationToken: cancellationToken);
            if (movie is null)
                return RedirectToAction("NotFoundPage", "Home");

            _MovieRepository.Delete(movie);
            await _MovieRepository.commitAsync(cancellationToken);

            return RedirectToAction(nameof(Index));
        }
    }
}
