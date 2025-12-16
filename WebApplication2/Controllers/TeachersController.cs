using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebApplication2.Models.Data;
using WebApplication2.Models.Entities;
using WebApplication2.Models.ViewModels;

namespace WebApplication2.Controllers
{
    public class TeachersController : Controller
    {
        private readonly StudentSuccessDbContext _context;

        public TeachersController(StudentSuccessDbContext context)
        {
            _context = context;
        }

        // GET: Teachers
        public async Task<IActionResult> Index(string departmentId = null)
        {
            var departments = await _context.Departments.ToListAsync();
            ViewBag.Departments = departments.Select(d => new Microsoft.AspNetCore.Mvc.Rendering.SelectListItem
            {
                Value = d.DepartmentId,
                Text = d.Name
            }).ToList();

            var teachers = await _context.Teachers.ToListAsync();

            if (!string.IsNullOrEmpty(departmentId) && departmentId != "all")
            {
                teachers = teachers.Where(t => t.DepartmentId == departmentId).ToList();
            }

            var teachersWithDetails = new List<TeacherWithDetails>();
            foreach (var teacher in teachers)
            {
                var department = departments.FirstOrDefault(d => d.DepartmentId == teacher.DepartmentId);
                var faculty = department != null
                    ? await _context.Faculties.FirstOrDefaultAsync(f => f.FacultyId == department.FacultyId)
                    : null;

                teachersWithDetails.Add(new TeacherWithDetails
                {
                    EmployeeNumber = teacher.EmployeeNumber,
                    FullName = teacher.FullName,
                    DepartmentId = teacher.DepartmentId,
                    DepartmentName = department?.Name ?? "Не вказано",
                    FacultyName = faculty?.Name ?? "Не вказано"
                });
            }

            ViewBag.SelectedDepartmentId = departmentId;
            return View(teachersWithDetails);
        }

        // GET: Teachers/Create
        public async Task<IActionResult> Create()
        {
            var departments = await _context.Departments.ToListAsync();
            ViewBag.Departments = departments.Select(d => new Microsoft.AspNetCore.Mvc.Rendering.SelectListItem
            {
                Value = d.DepartmentId,
                Text = d.Name
            }).ToList();
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Teacher teacher)
        {
            if (ModelState.IsValid)
            {
                _context.Add(teacher);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }

            var departments = await _context.Departments.ToListAsync();
            ViewBag.Departments = departments.Select(d => new Microsoft.AspNetCore.Mvc.Rendering.SelectListItem
            {
                Value = d.DepartmentId,
                Text = d.Name
            }).ToList();

            return View(teacher);
        }

        // ... остальные методы аналогично GroupsController
    }
}