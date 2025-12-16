using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebApplication2.Models.Data;
using WebApplication2.Models.Entities;

namespace WebApplication2.Controllers
{
    public class StudentsController : Controller
    {
        private readonly StudentSuccessDbContext _context;

        public StudentsController(StudentSuccessDbContext context)
        {
            _context = context;
        }

        // GET: Students
        public async Task<IActionResult> Index(string groupNumber = null)
        {
            var groups = await _context.Students
                .Select(s => s.GroupNumber)
                .Distinct()
                .Where(g => !string.IsNullOrEmpty(g))
                .ToListAsync();

            ViewBag.Groups = groups.Select(g => new Microsoft.AspNetCore.Mvc.Rendering.SelectListItem
            {
                Value = g,
                Text = g
            }).ToList();

            var students = await _context.Students.ToListAsync();

            if (!string.IsNullOrEmpty(groupNumber) && groupNumber != "all")
            {
                students = students.Where(s => s.GroupNumber == groupNumber).ToList();
            }

            ViewBag.SelectedGroup = groupNumber;
            return View(students);
        }

        // GET: Students/Create
        public async Task<IActionResult> Create()
        {
            var groups = await _context.Groups.ToListAsync();
            ViewBag.Groups = groups.Select(g => new Microsoft.AspNetCore.Mvc.Rendering.SelectListItem
            {
                Value = g.GroupNumber,
                Text = g.GroupNumber
            }).ToList();
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Student student)
        {
            if (ModelState.IsValid)
            {
                _context.Add(student);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }

            var groups = await _context.Groups.ToListAsync();
            ViewBag.Groups = groups.Select(g => new Microsoft.AspNetCore.Mvc.Rendering.SelectListItem
            {
                Value = g.GroupNumber,
                Text = g.GroupNumber
            }).ToList();

            return View(student);
        }

        // ... остальные методы аналогично
    }
}