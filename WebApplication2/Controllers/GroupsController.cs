using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebApplication2.Models.Data;
using WebApplication2.Models.Entities;
using WebApplication2.Models.ViewModels;

namespace WebApplication2.Controllers
{
    public class GroupsController : Controller
    {
        private readonly StudentSuccessDbContext _context;

        public GroupsController(StudentSuccessDbContext context)
        {
            _context = context;
        }

        // GET: Groups
        public async Task<IActionResult> Index(string departmentId = null)
        {
            // Получаем кафедры для фильтра
            var departments = await _context.Departments.ToListAsync();
            ViewBag.Departments = departments.Select(d => new Microsoft.AspNetCore.Mvc.Rendering.SelectListItem
            {
                Value = d.DepartmentId,
                Text = d.Name
            }).ToList();

            var groups = await _context.Groups.ToListAsync();

            // Фильтрация по кафедре
            if (!string.IsNullOrEmpty(departmentId) && departmentId != "all")
            {
                groups = groups.Where(g => g.DepartmentId == departmentId).ToList();
            }

            // Получаем информацию о кафедрах для отображения
            var groupsWithDetails = new List<GroupWithDetails>();
            foreach (var group in groups)
            {
                var department = departments.FirstOrDefault(d => d.DepartmentId == group.DepartmentId);
                var faculty = department != null
                    ? await _context.Faculties.FirstOrDefaultAsync(f => f.FacultyId == department.FacultyId)
                    : null;
                var studentCount = await _context.Students.CountAsync(s => s.GroupNumber == group.GroupNumber);

                groupsWithDetails.Add(new GroupWithDetails
                {
                    GroupNumber = group.GroupNumber,
                    DepartmentId = group.DepartmentId,
                    DepartmentName = department?.Name ?? "Не вказано",
                    FacultyName = faculty?.Name ?? "Не вказано",
                    StudentCount = studentCount
                });
            }

            ViewBag.SelectedDepartmentId = departmentId;
            return View(groupsWithDetails);
        }

        // GET: Groups/Create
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

        // POST: Groups/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Group group)
        {
            if (ModelState.IsValid)
            {
                _context.Add(group);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }

            var departments = await _context.Departments.ToListAsync();
            ViewBag.Departments = departments.Select(d => new Microsoft.AspNetCore.Mvc.Rendering.SelectListItem
            {
                Value = d.DepartmentId,
                Text = d.Name
            }).ToList();

            return View(group);
        }

        // GET: Groups/Edit/5
        public async Task<IActionResult> Edit(string id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var group = await _context.Groups.FindAsync(id);
            if (group == null)
            {
                return NotFound();
            }

            var departments = await _context.Departments.ToListAsync();
            ViewBag.Departments = departments.Select(d => new Microsoft.AspNetCore.Mvc.Rendering.SelectListItem
            {
                Value = d.DepartmentId,
                Text = d.Name,
                Selected = d.DepartmentId == group.DepartmentId
            }).ToList();

            return View(group);
        }

        // POST: Groups/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(string id, Group group)
        {
            if (id != group.GroupNumber)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(group);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!GroupExists(group.GroupNumber))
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

            var departments = await _context.Departments.ToListAsync();
            ViewBag.Departments = departments.Select(d => new Microsoft.AspNetCore.Mvc.Rendering.SelectListItem
            {
                Value = d.DepartmentId,
                Text = d.Name,
                Selected = d.DepartmentId == group.DepartmentId
            }).ToList();

            return View(group);
        }

        // GET: Groups/Delete/5
        public async Task<IActionResult> Delete(string id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var group = await _context.Groups
                .FirstOrDefaultAsync(m => m.GroupNumber == id);
            if (group == null)
            {
                return NotFound();
            }

            return View(group);
        }

        // POST: Groups/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(string id)
        {
            var group = await _context.Groups.FindAsync(id);
            _context.Groups.Remove(group);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool GroupExists(string id)
        {
            return _context.Groups.Any(e => e.GroupNumber == id);
        }
    }
}