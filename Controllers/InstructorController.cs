using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WindowsProgramming.Data;
using WindowsProgramming.Models;

namespace WindowsProgramming.Controllers
{
    public class InstructorController : Controller
    {
        private readonly ApplicationDbContext _context;

        public InstructorController(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index(string searchString)
        {
            var instructors = _context.Instructors.Include(i => i.Department).Include(i => i.Course).AsQueryable();
            if (!string.IsNullOrEmpty(searchString))
                instructors = instructors.Where(i => i.Name.Contains(searchString));
            return View(await instructors.ToListAsync());
        }

        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();
            var instructor = await _context.Instructors.Include(i => i.Department).Include(i => i.Course).FirstOrDefaultAsync(i => i.Id == id);
            if (instructor == null) return NotFound();
            return View(instructor);
        }

        public IActionResult Create()
        {
            ViewBag.Departments = _context.Departments.ToList();
            ViewBag.Courses = _context.Courses.ToList();
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(string Name, string Image, decimal Salary, string Address, int DepartmentId, int CourseId)
        {
            var instructor = new Instructor
            {
                Name = Name,
                Image = Image ?? "default.jpg",
                Salary = Salary,
                Address = Address,
                DepartmentId = DepartmentId,
                CourseId = CourseId
            };
            _context.Add(instructor);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();
            var instructor = await _context.Instructors.FindAsync(id);
            if (instructor == null) return NotFound();
            ViewBag.Departments = _context.Departments.ToList();
            ViewBag.Courses = _context.Courses.ToList();
            return View(instructor);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, string Name, string Image, decimal Salary, string Address, int DepartmentId, int CourseId)
        {
            var instructor = await _context.Instructors.FindAsync(id);
            if (instructor == null) return NotFound();
            instructor.Name = Name;
            instructor.Image = Image ?? instructor.Image;
            instructor.Salary = Salary;
            instructor.Address = Address;
            instructor.DepartmentId = DepartmentId;
            instructor.CourseId = CourseId;
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();
            var instructor = await _context.Instructors.Include(i => i.Department).Include(i => i.Course).FirstOrDefaultAsync(i => i.Id == id);
            if (instructor == null) return NotFound();
            return View(instructor);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var instructor = await _context.Instructors.FindAsync(id);
            if (instructor != null)
            {
                _context.Instructors.Remove(instructor);
                await _context.SaveChangesAsync();
            }
            return RedirectToAction(nameof(Index));
        }
    }
}