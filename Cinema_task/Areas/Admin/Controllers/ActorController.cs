using Cinema_task.DataAccess;
using Cinema_task.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Cinema_task.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = $"{SD.SUPER_ADMIN_ROLE},{SD.ADMIN_ROLE},{SD.EMPLOYEE_ROLE}")]

    public class ActorController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly IWebHostEnvironment _env;

        public ActorController(ApplicationDbContext context, IWebHostEnvironment env)
        {
            _context = context;
            _env = env;
        }

        // GET: Admin/Actor
        public IActionResult Index()
        {
            var actors = _context.Actors.AsNoTracking().ToList();
            return View(actors);
        }

        // GET: Admin/Actor/Create
        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }

        // POST: Admin/Actor/Create
        [HttpPost]
        public IActionResult Create(Actor actor, IFormFile file)
        {
            if (!ModelState.IsValid)
                return View(actor);

            if (file != null && file.Length > 0)
            {
                var fileName = Guid.NewGuid().ToString() + Path.GetExtension(file.FileName);
                var filePath = Path.Combine(_env.WebRootPath, "images", fileName);

                using (var stream = System.IO.File.Create(filePath))
                {
                    file.CopyTo(stream);
                }

                actor.Image = fileName;
            }

            _context.Actors.Add(actor);
            _context.SaveChanges();

            return RedirectToAction(nameof(Index));
        }

        // GET: Admin/Actor/Edit/5
        [HttpGet]
        [Authorize(Roles = $"{SD.SUPER_ADMIN_ROLE},{SD.ADMIN_ROLE}")]

        public IActionResult Edit(int id)
        {
            var actor = _context.Actors.Find(id);
            if (actor == null) return RedirectToAction("NotFoundPage", "Home");

            return View(actor);
        }

        // POST: Admin/Actor/Edit
        [HttpPost]
        [Authorize(Roles = $"{SD.SUPER_ADMIN_ROLE},{SD.ADMIN_ROLE}")]

        public IActionResult Edit(Actor actor, IFormFile file)
        {
            if (!ModelState.IsValid)
                return View(actor);

            var actorInDb = _context.Actors.AsNoTracking().FirstOrDefault(a => a.Id == actor.Id);
            if (actorInDb == null) return RedirectToAction("NotFoundPage", "Home");

            // handle image
            if (file != null && file.Length > 0)
            {
                var fileName = Guid.NewGuid().ToString() + Path.GetExtension(file.FileName);
                var filePath = Path.Combine(_env.WebRootPath, "images", fileName);
                using (var stream = System.IO.File.Create(filePath))
                {
                    file.CopyTo(stream);
                }
                actor.Image = fileName;
            }
            else
            {
                // keep existing image if no new uploaded
                actor.Image = actorInDb.Image;
            }

            _context.Actors.Update(actor);
            _context.SaveChanges();

            return RedirectToAction(nameof(Index));
        }

        // GET: Admin/Actor/Delete/5
        [Authorize(Roles = $"{SD.SUPER_ADMIN_ROLE},{SD.ADMIN_ROLE}")]
        public IActionResult Delete(int id)
        {
            var actor = _context.Actors.Find(id);
            if (actor == null) return RedirectToAction("NotFoundPage", "Home");

            _context.Actors.Remove(actor);
            _context.SaveChanges();
            return RedirectToAction(nameof(Index));
        }
    }
}
