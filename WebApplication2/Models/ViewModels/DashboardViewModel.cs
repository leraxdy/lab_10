using System.Collections.Generic;
using System.Linq;
using WebApplication2.Models.Entities;

namespace WebApplication2.Models.ViewModels
{
    public class DashboardViewModel
    {
        public int TotalFaculties { get; set; }
        public int TotalDepartments { get; set; }
        public int TotalStudents { get; set; }
        public int TotalTeachers { get; set; }
        public List<PerformanceRecord> RecentGrades { get; set; }

        // Свойство для проверки наличия данных
        public bool HasRecentGrades => RecentGrades?.Any() ?? false;
    }
}