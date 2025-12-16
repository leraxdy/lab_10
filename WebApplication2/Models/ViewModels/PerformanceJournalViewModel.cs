using System.Collections.Generic;
using System.Linq;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace WebApplication2.Models.ViewModels
{
    public class PerformanceJournalViewModel
    {
        public List<SelectListItem> Subjects { get; set; }
        public List<SelectListItem> Groups { get; set; }
        public int? SelectedSubjectId { get; set; }
        public string SelectedGroup { get; set; }
        public List<JournalRecord> Records { get; set; }

        // Свойства для проверки
        public bool HasSubjects => Subjects?.Any() ?? false;
        public bool HasGroups => Groups?.Any() ?? false;
        public bool HasRecords => Records?.Any() ?? false;
    }
}