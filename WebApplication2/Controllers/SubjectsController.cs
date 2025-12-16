using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebApplication2.Models.Data;
using WebApplication2.Models.Entities;
using WebApplication2.Models.ViewModels;

namespace WebApplication2.Controllers
{
    public class SubjectsController : Controller
    {
        private readonly StudentSuccessDbContext _context;

        public SubjectsController(StudentSuccessDbContext context)
        {
            _context = context;
        }

        // GET: Subjects
        public async Task<IActionResult> Index(string departmentId = null)
        {
            var departments = await _context.Departments.ToListAsync();
            ViewBag.Departments = departments.Select(d => new Microsoft.AspNetCore.Mvc.Rendering.SelectListItem
            {
                Value = d.DepartmentId,
                Text = d.Name
            }).ToList();

            var teachers = await _context.Teachers.ToListAsync();
            var subjects = await _context.Subjects.ToListAsync();

            if (!string.IsNullOrEmpty(departmentId) && departmentId != "all")
            {
                subjects = subjects.Where(s => s.DepartmentId == departmentId).ToList();
            }

            var subjectsWithDetails = new List<SubjectWithDetails>();
            foreach (var subject in subjects)
            {
                var department = departments.FirstOrDefault(d => d.DepartmentId == subject.DepartmentId);
                var faculty = department != null
                    ? await _context.Faculties.FirstOrDefaultAsync(f => f.FacultyId == department.FacultyId)
                    : null;
                var teacher = teachers.FirstOrDefault(t => t.EmployeeNumber == subject.TeacherId);

                subjectsWithDetails.Add(new SubjectWithDetails
                {
                    SubjectId = subject.SubjectId,
                    Name = subject.Name,
                    TeacherId = subject.TeacherId,
                    TeacherName = teacher?.FullName ?? "Не вказано",
                    DepartmentId = subject.DepartmentId,
                    DepartmentName = department?.Name ?? "Не вказано",
                    FacultyName = faculty?.Name ?? "Не вказано"
                });
            }

            ViewBag.SelectedDepartmentId = departmentId;
            return View(subjectsWithDetails);
        }

        // GET: Subjects/Create
        public async Task<IActionResult> Create()
        {
            var departments = await _context.Departments.ToListAsync();
            var teachers = await _context.Teachers.ToListAsync();

            ViewBag.Departments = departments.Select(d => new Microsoft.AspNetCore.Mvc.Rendering.SelectListItem
            {
                Value = d.DepartmentId,
                Text = d.Name
            }).ToList();

            ViewBag.Teachers = teachers.Select(t => new Microsoft.AspNetCore.Mvc.Rendering.SelectListItem
            {
                Value = t.EmployeeNumber,
                Text = t.FullName
            }).ToList();

            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Subject subject)
        {
            if (ModelState.IsValid)
            {
                _context.Add(subject);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }

            var departments = await _context.Departments.ToListAsync();
            var teachers = await _context.Teachers.ToListAsync();

            ViewBag.Departments = departments.Select(d => new Microsoft.AspNetCore.Mvc.Rendering.SelectListItem
            {
                Value = d.DepartmentId,
                Text = d.Name
            }).ToList();

            ViewBag.Teachers = teachers.Select(t => new Microsoft.AspNetCore.Mvc.Rendering.SelectListItem
            {
                Value = t.EmployeeNumber,
                Text = t.FullName
            }).ToList();

            return View(subject);
        }

        // ... остальные методы
    }
}