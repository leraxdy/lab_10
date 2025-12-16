using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata;
using WebApplication2.Models.Entities;

namespace WebApplication2.Models.Data
{
    public class StudentSuccessDbContext : DbContext
    {
        public StudentSuccessDbContext(DbContextOptions<StudentSuccessDbContext> options)
            : base(options)
        {
        }

        public DbSet<Faculty> Faculties { get; set; }
        public DbSet<Department> Departments { get; set; }
        public DbSet<Group> Groups { get; set; }
        public DbSet<Student> Students { get; set; }
        public DbSet<Teacher> Teachers { get; set; }
        public DbSet<Subject> Subjects { get; set; }
        public DbSet<PerformanceRecord> PerformanceRecords { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // 1. Факультети
            modelBuilder.Entity<Faculty>(entity =>
            {
                entity.ToTable("Факультети", "Dev");
                entity.HasKey(e => e.FacultyId);
                entity.Property(e => e.FacultyId)
                    .HasColumnName("індентифікатор факультету")
                    .HasMaxLength(5);
                entity.Property(e => e.Name)
                    .IsRequired()
                    .HasColumnName("назва факультету")
                    .HasMaxLength(100);
                entity.Property(e => e.DeanName)
                    .IsRequired()
                    .HasColumnName("ПІБ декана")
                    .HasMaxLength(100);
                entity.Property(e => e.BuildingNumber)
                    .HasColumnName("номер корпусу");
                entity.Property(e => e.PhoneNumber)
                    .HasColumnName("номер телефону")
                    .HasMaxLength(10);
            });

            // 2. Кафедри
            modelBuilder.Entity<Department>(entity =>
            {
                entity.ToTable("Кафедри", "Dev");
                entity.HasKey(e => e.DepartmentId);
                entity.Property(e => e.DepartmentId)
                    .HasColumnName("ідентифікатор кафедри")
                    .HasMaxLength(5);
                entity.Property(e => e.Name)
                    .IsRequired()
                    .HasColumnName("назва кафедри")
                    .HasMaxLength(100);
                entity.Property(e => e.DeanName)
                    .IsRequired()
                    .HasColumnName("ПІБ декана")
                    .HasMaxLength(100);
                entity.Property(e => e.FacultyId)
                    .HasColumnName("ідентифікатор факультету")
                    .HasMaxLength(5);
                entity.Property(e => e.HeadName)
                    .IsRequired()
                    .HasColumnName("ПІБ завідувача")
                    .HasMaxLength(100);
            });

            // 3. Групи (УБЕДИТЕСЬ ЧТО ЕСТЬ ПЕРВИЧНЫЙ КЛЮЧ)
            modelBuilder.Entity<Group>(entity =>
            {
                entity.ToTable("Групи", "Dev");
                entity.HasKey(e => e.GroupNumber); // Явно указываем первичный ключ
                entity.Property(e => e.GroupNumber)
                    .HasColumnName("номер групи")
                    .HasMaxLength(5);
                entity.Property(e => e.DepartmentId)
                    .HasColumnName("кафедра")
                    .HasMaxLength(5);
            });

            // 4. Студенти
            modelBuilder.Entity<Student>(entity =>
            {
                entity.ToTable("Студенти", "Dev");
                entity.HasKey(e => e.RecordBookNumber);
                entity.Property(e => e.RecordBookNumber)
                    .HasColumnName("номер залікової книги")
                    .HasMaxLength(7);
                entity.Property(e => e.FullName)
                    .IsRequired()
                    .HasColumnName("ПІБ")
                    .HasMaxLength(100);
                entity.Property(e => e.GroupNumber)
                    .HasColumnName("група")
                    .HasMaxLength(5);
            });

            // 5. Викладачі
            modelBuilder.Entity<Teacher>(entity =>
            {
                entity.ToTable("Викладачі", "Dev");
                entity.HasKey(e => e.EmployeeNumber);
                entity.Property(e => e.EmployeeNumber)
                    .HasColumnName("Табельний номер")
                    .HasMaxLength(5);
                entity.Property(e => e.FullName)
                    .HasColumnName("ПІБ")
                    .HasMaxLength(100);
                entity.Property(e => e.DepartmentId)
                    .HasColumnName("кафедра")
                    .HasMaxLength(5);
            });

            // 6. Дисципліни
            modelBuilder.Entity<Subject>(entity =>
            {
                entity.ToTable("Дисципліни", "dbo");
                entity.HasKey(e => e.SubjectId);
                entity.Property(e => e.SubjectId)
                    .HasColumnName("ідентифікатор дисципліни")
                    .ValueGeneratedOnAdd();
                entity.Property(e => e.Name)
                    .HasColumnName("назва дисципліни")
                    .HasMaxLength(50);
                entity.Property(e => e.TeacherId)
                    .HasColumnName("викладач")
                    .HasMaxLength(5);
                entity.Property(e => e.DepartmentId)
                    .HasColumnName("кафедра")
                    .HasMaxLength(5);
            });

            // 7. Успішність
            modelBuilder.Entity<PerformanceRecord>(entity =>
            {
                entity.ToTable("Успішність", "dbo");
                entity.HasKey(e => e.RecordId);
                entity.Property(e => e.RecordId)
                    .HasColumnName("ідентифікатор")
                    .ValueGeneratedOnAdd();
                entity.Property(e => e.SubjectId)
                    .HasColumnName("дисципліна");
                entity.Property(e => e.StudentId)
                    .HasColumnName("студент")
                    .HasMaxLength(7);
                entity.Property(e => e.Grade)
                    .HasColumnName("оцінка");
            });
        }
    }
}