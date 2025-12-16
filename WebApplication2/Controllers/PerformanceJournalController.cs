using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using WebApplication2.Models.Data;
using WebApplication2.Models.ViewModels;

namespace WebApplication2.Controllers
{
    public class PerformanceJournalController : Controller
    {
        private readonly StudentSuccessDbContext _context;

        public PerformanceJournalController(StudentSuccessDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index(int? subjectId = null, string group = null)
        {
            // Получаем список дисциплин
            var subjects = await _context.Subjects.ToListAsync();
            var subjectList = subjects.Select(s => new Microsoft.AspNetCore.Mvc.Rendering.SelectListItem
            {
                Value = s.SubjectId.ToString(),
                Text = s.Name
            }).ToList();

            // Получаем список групп
            var groups = await _context.Students
                .Select(s => s.GroupNumber)
                .Distinct()
                .Where(g => !string.IsNullOrEmpty(g))
                .ToListAsync();

            var groupList = groups.Select(g => new Microsoft.AspNetCore.Mvc.Rendering.SelectListItem
            {
                Value = g,
                Text = g
            }).ToList();

            var viewModel = new PerformanceJournalViewModel
            {
                Subjects = subjectList,
                Groups = groupList,
                SelectedSubjectId = subjectId,
                SelectedGroup = group,
                Records = new List<JournalRecord>()
            };

            // Если есть параметры фильтрации, вызываем запрос
            if (subjectId.HasValue || !string.IsNullOrEmpty(group))
            {
                viewModel.Records = await GetPerformanceJournalRecords(subjectId, group);
            }

            return View(viewModel);
        }

        private async Task<List<JournalRecord>> GetPerformanceJournalRecords(int? subjectId, string group)
        {
            var records = new List<JournalRecord>();

            // Используем прямое SQL-подключение для вызова представления из вашей БД
            using (var connection = new SqlConnection(_context.Database.GetConnectionString()))
            {
                await connection.OpenAsync();

                var command = connection.CreateCommand();
                command.CommandText = @"
                    SELECT j.Група, j.Студент, j.Дисципліна, 
                           j.Оцінка, j.Кафедра, j.Факультет, j.Номер_заліковки
                    FROM dbo.[Журнал_всіх_груп] j
                    WHERE (@subjectId IS NULL OR 
                           j.ID_запису IN (SELECT [ідентифікатор] FROM dbo.Успішність 
                                          WHERE [дисципліна] = @subjectId))
                      AND (@group IS NULL OR j.Група = @group)
                    ORDER BY j.Група, j.Студент";

                command.Parameters.AddWithValue("@subjectId", subjectId ?? (object)DBNull.Value);
                command.Parameters.AddWithValue("@group", group ?? (object)DBNull.Value);

                using (var reader = await command.ExecuteReaderAsync())
                {
                    while (await reader.ReadAsync())
                    {
                        var record = new JournalRecord
                        {
                            Group = reader["Група"]?.ToString() ?? "",
                            Student = reader["Студент"]?.ToString() ?? "",
                            Subject = reader["Дисципліна"]?.ToString() ?? "",
                            Grade = reader["Оцінка"] as int? ?? 0,
                            Department = reader["Кафедра"]?.ToString() ?? "",
                            Faculty = reader["Факультет"]?.ToString() ?? "",
                            RecordBookNumber = reader["Номер_заліковки"]?.ToString() ?? ""
                        };
                        records.Add(record);
                    }
                }
            }

            return records;
        }
    }
}