using Microsoft.EntityFrameworkCore;
using EmployeeProjectTrackerAPI.Models;

namespace EmployeeProjectTrackerAPI.Models
{
    public class ProjectDbContext : DbContext
    {
        public ProjectDbContext(DbContextOptions<ProjectDbContext> options) : base(options) { }

        public DbSet<Project> Projects { get; set; }
        public DbSet<Employee> Employees { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // One-to-Many relationship
            modelBuilder.Entity<Project>()
                .HasMany(p => p.Employees)
                .WithOne(e => e.Project)
                .HasForeignKey(e => e.ProjectId)
                .OnDelete(DeleteBehavior.Cascade);

            // Unique constraints
            modelBuilder.Entity<Project>()
                .HasIndex(p => p.ProjectCode)
                .IsUnique();

            modelBuilder.Entity<Employee>()
                .HasIndex(e => e.EmployeeCode)
                .IsUnique();

            modelBuilder.Entity<Employee>()
                .HasIndex(e => e.Email)
                .IsUnique();

            // Seed Data
            modelBuilder.Entity<Project>().HasData(
                new Project
                {
                    ProjectId = 1,
                    ProjectCode = "PRJ001",
                    ProjectName = "Employee Portal",
                    StartDate = new DateTime(2025, 1, 1),
                    Budget = 500000
                }
            );

            modelBuilder.Entity<Employee>().HasData(
                new Employee
                {
                    EmployeeId = 1,
                    EmployeeCode = "EMP001",
                    FullName = "Purva",
                    Email = "purva@gmail.com",
                    Designation = "Developer",
                    Salary = 80000,
                    ProjectId = 1
                },
                new Employee
                {
                    EmployeeId = 2,
                    EmployeeCode = "EMP002",
                    FullName = "Janani",
                    Email = "janani@gmail.com",
                    Designation = "Tester",
                    Salary = 60000,
                    ProjectId = 1
                }
            );
        }
    }
}
