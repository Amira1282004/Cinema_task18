using Cinema_task.DataAccess;
using Cinema_task.Models;
using Cinema_task.Models;
using Cinema_task.Repository;
using Cinema_task.Repository.IRepository;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Threading;
using System.Threading.Tasks;

namespace Cinema_task.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = $"{SD.SUPER_ADMIN_ROLE},{SD.ADMIN_ROLE},{SD.EMPLOYEE_ROLE}")]

    public class CinemaController : Controller
    {
       
        private IRepository<Cinema> _CinemaRepository;
        public CinemaController(IRepository<Cinema> cinemaRepository)
        {
            _CinemaRepository = cinemaRepository;
        }
        public async Task<IActionResult> Index(CancellationToken cancellationToken)
        {
            var cinema = await _CinemaRepository.GetAsync(cancellationToken: cancellationToken);
            return View(cinema.AsEnumerable());
        }
        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Create(Cinema cinema, IFormFile file, CancellationToken cancellationToken)
        {
            if (file is not null && file.Length > 0)
            {
                var fileName = Guid.NewGuid().ToString() + Path.GetExtension(file.FileName);
                var filePath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot//Images", fileName);

              
                using (var stream = System.IO.File.Create(filePath))
                {
                    file.CopyTo(stream);
                }

                cinema.ImgPath = fileName;
            }

            await _CinemaRepository.CreateAsync(cinema, cancellationToken);

            await _CinemaRepository.commitAsync(cancellationToken);

            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        [Authorize(Roles = $"{SD.SUPER_ADMIN_ROLE},{SD.ADMIN_ROLE}")]

        public async Task<IActionResult> Edit(int id, CancellationToken cancellationToken)
        {
            var brand = await _CinemaRepository.GetoneAsync(e => e.Id == id, cancellationToken: cancellationToken);


            if (brand is null)
                return RedirectToAction("NotFoundPage", "Home");

            return View(brand);
        }

        [HttpPost]
        [Authorize(Roles = $"{SD.SUPER_ADMIN_ROLE},{SD.ADMIN_ROLE}")]

        public async Task<IActionResult> Edit(Cinema cinema, IFormFile file, CancellationToken cancellationToken)
        {
            var CinemaInDB = await _CinemaRepository.GetoneAsync(e => e.Id == cinema.Id, cancellationToken: cancellationToken);

            if (CinemaInDB is null)
                return RedirectToAction("NotFoundPage", "Home");

            if (file is not null)
            {
                if (file.Length > 0)
                {
                    var fileName = Guid.NewGuid().ToString() + Path.GetExtension(file.FileName);
                    var filePath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot//Images", fileName);

                  
                    using (var stream = System.IO.File.Create(filePath))
                    {
                        file.CopyTo(stream);
                    }

                    cinema.ImgPath = fileName;
                }
            }
            else
            {
                cinema.ImgPath = CinemaInDB.ImgPath;
            }
            _CinemaRepository.Update(cinema);
            await _CinemaRepository.commitAsync(cancellationToken);

            return RedirectToAction(nameof(Index));
        }
        [Authorize(Roles = $"{SD.SUPER_ADMIN_ROLE},{SD.ADMIN_ROLE}")]
        public async Task<IActionResult> Delete(int id, CancellationToken cancellationToken)
        {
            var cinema = await _CinemaRepository.GetoneAsync(e => e.Id == id, cancellationToken: cancellationToken);


            if (cinema is null)
                return RedirectToAction("NotFoundPage", "Home");

            _CinemaRepository.Delete(cinema);
            await _CinemaRepository.commitAsync(cancellationToken);
            return RedirectToAction(nameof(Index));
        }
    }
}