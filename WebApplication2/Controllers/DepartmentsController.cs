using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebApplication2.Models.Data;
using WebApplication2.Models.ViewModels;

namespace WebApplication2.Controllers
{
    public class DepartmentsController : Controller
    {
        private readonly StudentSuccessDbContext _context;

        public DepartmentsController(StudentSuccessDbContext context)
        {
            _context = context;
        }

        // GET: Departments
        public async Task<IActionResult> Index(string facultyId = null)
        {
            // Получаем все факультеты для выпадающего списка
            var faculties = await _context.Faculties.ToListAsync();
            ViewBag.Faculties = faculties.Select(f => new Microsoft.AspNetCore.Mvc.Rendering.SelectListItem
            {
                Value = f.FacultyId,
                Text = f.Name
            }).ToList();

            var departmentsQuery = _context.Departments.AsQueryable();

            // Фильтрация по факультету, если выбран
            if (!string.IsNullOrEmpty(facultyId) && facultyId != "all")
            {
                departmentsQuery = departmentsQuery.Where(d => d.FacultyId == facultyId);
            }

            // Получаем департаменты с именами факультетов
            var departments = await departmentsQuery
                .Join(_context.Faculties,
                    d => d.FacultyId,
                    f => f.FacultyId,
                    (d, f) => new DepartmentWithFaculty
                    {
                        DepartmentId = d.DepartmentId,
                        Name = d.Name,
                        DeanName = d.DeanName,
                        HeadName = d.HeadName,
                        FacultyId = d.FacultyId,
                        FacultyName = f.Name
                    })
                .ToListAsync();

            ViewBag.SelectedFacultyId = facultyId;
            return View(departments);
        }

        // GET: Departments/Create
        public async Task<IActionResult> Create()
        {
            // Получаем факультеты для выпадающего списка
            var faculties = await _context.Faculties.ToListAsync();
            ViewBag.Faculties = faculties.Select(f => new Microsoft.AspNetCore.Mvc.Rendering.SelectListItem
            {
                Value = f.FacultyId,
                Text = f.Name
            }).ToList();

            return View();
        }

        // POST: Departments/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(WebApplication2.Models.Entities.Department department)
        {
            if (ModelState.IsValid)
            {
                _context.Add(department);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }

            // Если есть ошибки, перезагружаем список факультетов
            var faculties = await _context.Faculties.ToListAsync();
            ViewBag.Faculties = faculties.Select(f => new Microsoft.AspNetCore.Mvc.Rendering.SelectListItem
            {
                Value = f.FacultyId,
                Text = f.Name
            }).ToList();

            return View(department);
        }

        // GET: Departments/Edit/5
        public async Task<IActionResult> Edit(string id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var department = await _context.Departments.FindAsync(id);
            if (department == null)
            {
                return NotFound();
            }

            // Получаем факультеты для выпадающего списка
            var faculties = await _context.Faculties.ToListAsync();
            ViewBag.Faculties = faculties.Select(f => new Microsoft.AspNetCore.Mvc.Rendering.SelectListItem
            {
                Value = f.FacultyId,
                Text = f.Name,
                Selected = f.FacultyId == department.FacultyId
            }).ToList();

            return View(department);
        }

        // POST: Departments/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(string id, WebApplication2.Models.Entities.Department department)
        {
            if (id != department.DepartmentId)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(department);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!DepartmentExists(department.DepartmentId))
                    {
                        return NotFound();
                    }
                    else
                    {
                        throw;
                    }
                }
                return RedirectToAction(nameof(Index));
            }

            // Если есть ошибки, перезагружаем список факультетов
            var faculties = await _context.Faculties.ToListAsync();
            ViewBag.Faculties = faculties.Select(f => new Microsoft.AspNetCore.Mvc.Rendering.SelectListItem
            {
                Value = f.FacultyId,
                Text = f.Name,
                Selected = f.FacultyId == department.FacultyId
            }).ToList();

            return View(department);
        }

        // GET: Departments/Delete/5
        public async Task<IActionResult> Delete(string id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var department = await _context.Departments
                .FirstOrDefaultAsync(m => m.DepartmentId == id);
            if (department == null)
            {
                return NotFound();
            }

            return View(department);
        }

        // POST: Departments/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(string id)
        {
            var department = await _context.Departments.FindAsync(id);
            _context.Departments.Remove(department);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool DepartmentExists(string id)
        {
            return _context.Departments.Any(e => e.DepartmentId == id);
        }
    }
}