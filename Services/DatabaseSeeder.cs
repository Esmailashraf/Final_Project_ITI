using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using MVC_LAP2.Models;

namespace MVC_LAP2.Services
{
    public class DatabaseSeeder
    {
        private readonly AppDbContext _context;
        private readonly ILogger<DatabaseSeeder> _logger;

        public DatabaseSeeder(AppDbContext context, ILogger<DatabaseSeeder> logger)
        {
            _context = context;
            _logger = logger;
        }

        public async Task SeedAsync()
        {
            try
            {
                // Check if data already exists
                if (await _context.Departments.AnyAsync())
                {
                    _logger.LogInformation("Database already contains data. Skipping seeding.");
                    return;
                }

                _logger.LogInformation("Starting database seeding...");

                // Seed Departments
                var departments = new List<Department>
                {
                    new Department { DeptName = "Computer Science" },
                    new Department { DeptName = "Mathematics" },
                    new Department { DeptName = "Physics" },
                    new Department { DeptName = "Chemistry" },
                    new Department { DeptName = "Biology" }
                };

                await _context.Departments.AddRangeAsync(departments);
                await _context.SaveChangesAsync();

                _logger.LogInformation("Added {Count} departments", departments.Count);

                // Seed Students
                var students = new List<Student>
                {
                    new Student { Name = "John Doe", Age = 20, Email = "john.doe@email.com", Address = "123 Main St, City", DepartmentId = departments[0].Id },
                    new Student { Name = "Jane Smith", Age = 19, Email = "jane.smith@email.com", Address = "456 Oak Ave, Town", DepartmentId = departments[0].Id },
                    new Student { Name = "Mike Johnson", Age = 21, Email = "mike.johnson@email.com", Address = "789 Pine Rd, Village", DepartmentId = departments[1].Id },
                    new Student { Name = "Sarah Wilson", Age = 20, Email = "sarah.wilson@email.com", Address = "321 Elm St, Borough", DepartmentId = departments[1].Id },
                    new Student { Name = "David Brown", Age = 22, Email = "david.brown@email.com", Address = "654 Maple Dr, County", DepartmentId = departments[2].Id },
                    new Student { Name = "Emily Davis", Age = 19, Email = "emily.davis@email.com", Address = "987 Cedar Ln, District", DepartmentId = departments[3].Id },
                    new Student { Name = "Robert Miller", Age = 21, Email = "robert.miller@email.com", Address = "147 Birch Way, Region", DepartmentId = departments[4].Id },
                    new Student { Name = "Lisa Garcia", Age = 20, Email = "lisa.garcia@email.com", Address = "258 Spruce Ct, Area", DepartmentId = departments[0].Id }
                };

                await _context.Students.AddRangeAsync(students);
                await _context.SaveChangesAsync();

                _logger.LogInformation("Added {Count} students", students.Count);
                _logger.LogInformation("Database seeding completed successfully.");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "An error occurred while seeding the database");
                throw;
            }
        }
    }
} 