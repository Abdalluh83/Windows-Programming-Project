using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WindowsProgramming.Data;
using WindowsProgramming.Models;

namespace WindowsProgramming.Controllers
{
    public class TraineeController : Controller
    {
        private readonly ApplicationDbContext _context;

        public TraineeController(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            return View(await _context.Trainees.Include(t => t.Department).ToListAsync());
        }

        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();
            var trainee = await _context.Trainees.Include(t => t.Department).FirstOrDefaultAsync(t => t.Id == id);
            if (trainee == null) return NotFound();
            return View(trainee);
        }

        public IActionResult Create()
        {
            ViewBag.Departments = _context.Departments.ToList();
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(string Name, string Image, string Address, int Grade, int DepartmentId)
        {
            var trainee = new Trainee
            {
                Name = Name,
                Image = Image ?? "default.jpg",
                Address = Address,
                Grade = Grade,
                DepartmentId = DepartmentId
            };
            _context.Add(trainee);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();
            var trainee = await _context.Trainees.FindAsync(id);
            if (trainee == null) return NotFound();
            ViewBag.Departments = _context.Departments.ToList();
            return View(trainee);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, string Name, string Image, string Address, int Grade, int DepartmentId)
        {
            var trainee = await _context.Trainees.FindAsync(id);
            if (trainee == null) return NotFound();
            trainee.Name = Name;
            trainee.Image = Image ?? trainee.Image;
            trainee.Address = Address;
            trainee.Grade = Grade;
            trainee.DepartmentId = DepartmentId;
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();
            var trainee = await _context.Trainees.Include(t => t.Department).FirstOrDefaultAsync(t => t.Id == id);
            if (trainee == null) return NotFound();
            return View(trainee);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var trainee = await _context.Trainees.FindAsync(id);
            if (trainee != null)
            {
                _context.Trainees.Remove(trainee);
                await _context.SaveChangesAsync();
            }
            return RedirectToAction(nameof(Index));
        }
    }
}