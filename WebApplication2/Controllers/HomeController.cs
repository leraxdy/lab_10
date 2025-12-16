using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebApplication2.Models.Data;
using WebApplication2.Models.ViewModels;

namespace WebApplication2.Controllers
{
    public class HomeController : Controller
    {
        private readonly StudentSuccessDbContext _context;

        public HomeController(StudentSuccessDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            var dashboardData = new DashboardViewModel
            {
                TotalFaculties = await _context.Faculties.CountAsync(),
                TotalDepartments = await _context.Departments.CountAsync(),
                TotalStudents = await _context.Students.CountAsync(),
                TotalTeachers = await _context.Teachers.CountAsync(),
                RecentGrades = await _context.PerformanceRecords
                    .OrderByDescending(p => p.RecordId)
                    .Take(10)
                    .ToListAsync()
            };

            return View(dashboardData);
        }
    }
}