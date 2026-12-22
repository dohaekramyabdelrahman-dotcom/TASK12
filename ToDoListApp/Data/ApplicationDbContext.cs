using Microsoft.EntityFrameworkCore;
using ToDoListApp.Models;

namespace ToDoListApp.Data
{
    public class ApplicationDbContext : DbContext
    {
        public DbSet<TodoList> TodoLists { get; set; }
        public DbSet<User> Users { get; set; }
        override protected void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            base.OnConfiguring(optionsBuilder);
            optionsBuilder.UseSqlServer("Data Source=.;Integrated Security=True; initial catalog =ToDoListApp ;Connect Timeout=30;Encrypt=True;Trust Server Certificate=True;");
        }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<User>().HasData(
                new User { Id = 1, Name = "Doha" },
                new User { Id = 2, Name = "Ahmed" },
                new User { Id = 3, Name = "Mariam" },
                new User { Id = 4, Name = "Omar" },
                new User { Id = 5, Name = "Sara" }
            );
            modelBuilder.Entity<TodoList>().HasData(
    new TodoList
    {
        Id = 1,
        Title = "EF Core Exercises",
        Description = "Entity Framework Core Exercises",
        DeadLine = new DateTime(2026, 12, 25),
        Filename = "EF-Core-Exercises.pdf",
        FilePath = "/Files/EF-Core-Exercises.pdf",
        FileType = ".pdf"
    },
    new TodoList
    {
        Id = 2,
        Title = "Examination System Task",
        Description = "Examination System Project",
        DeadLine = new DateTime(2026, 12, 27),
        Filename = "Examination_System_Task.pdf",
        FilePath = "/Files/Examination_System_Task.pdf",
        FileType = ".pdf"
    },
    new TodoList
    {
        Id = 3,
        Title = "Hospital Management System",
        Description = "Hospital Management System Project",
        DeadLine = new DateTime(2026, 12, 30),
        Filename = "hospital management system.pdf",
        FilePath = "/Files/hospital management system.pdf",
        FileType = ".pdf"
    }

);
        }
    }
}
