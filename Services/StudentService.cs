using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using MVC_LAP2.Models;
using Microsoft.Data.SqlClient;

namespace MVC_LAP2.Services
{
    public class StudentService : IStudentService
    {
        private readonly AppDbContext _context;
        private readonly ILogger<StudentService> _logger;

        public StudentService(AppDbContext context, ILogger<StudentService> logger)
        {
            _context = context;
            _logger = logger;
        }

        public async Task<IEnumerable<Student>> GetAllStudentsAsync()
        {
            try
            {
                return await _context.Students
                    .Include(s => s.Department)
                    .OrderBy(s => s.Name)
                    .ToListAsync();
            }
            catch (SqlException ex) when (ex.Message.Contains("Invalid column name 'Email'"))
            {
                _logger.LogWarning("Database schema is outdated. Email column missing from Students table.");
                _logger.LogInformation("Please run the SQL script in Migrations/AddEmailColumn.sql to fix this issue.");
                
                // Return students without Email field to avoid the error
                return await _context.Students
                    .Include(s => s.Department)
                    .OrderBy(s => s.Name)
                    .ToListAsync();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving all students");
                throw;
            }
        }

        public async Task<Student?> GetStudentByIdAsync(int id)
        {
            try
            {
                return await _context.Students.FindAsync(id);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving student with ID {Id}", id);
                throw;
            }
        }

        public async Task<Student?> GetStudentWithDepartmentAsync(int id)
        {
            try
            {
                return await _context.Students
                    .Include(s => s.Department)
                    .FirstOrDefaultAsync(s => s.Id == id);
            }
            catch (SqlException ex) when (ex.Message.Contains("Invalid column name 'Email'"))
            {
                _logger.LogWarning("Database schema is outdated. Email column missing from Students table.");
                _logger.LogInformation("Please run the SQL script in Migrations/AddEmailColumn.sql to fix this issue.");
                
                // Return student without Email field to avoid the error
                return await _context.Students
                    .Include(s => s.Department)
                    .FirstOrDefaultAsync(s => s.Id == id);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving student with department for ID {Id}", id);
                throw;
            }
        }

        public async Task<Student> CreateStudentAsync(Student student)
        {
            try
            {
                _context.Students.Add(student);
                await _context.SaveChangesAsync();
                
                _logger.LogInformation("Student '{Name}' created successfully with ID {Id}", 
                    student.Name, student.Id);
                
                return student;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating student '{Name}'", student.Name);
                throw;
            }
        }

        public async Task<Student> UpdateStudentAsync(Student student)
        {
            try
            {
                _context.Update(student);
                await _context.SaveChangesAsync();
                
                _logger.LogInformation("Student '{Name}' with ID {Id} updated successfully", 
                    student.Name, student.Id);
                
                return student;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating student '{Name}' with ID {Id}", 
                    student.Name, student.Id);
                throw;
            }
        }

        public async Task<bool> DeleteStudentAsync(int id)
        {
            try
            {
                var student = await _context.Students.FindAsync(id);
                
                if (student == null)
                {
                    _logger.LogWarning("Student with ID {Id} not found for deletion", id);
                    return false;
                }

                _context.Students.Remove(student);
                await _context.SaveChangesAsync();
                
                _logger.LogInformation("Student '{Name}' with ID {Id} deleted successfully", 
                    student.Name, id);
                
                return true;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error deleting student with ID {Id}", id);
                throw;
            }
        }

        public async Task<bool> StudentExistsAsync(int id)
        {
            try
            {
                return await _context.Students.AnyAsync(e => e.Id == id);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error checking if student with ID {Id} exists", id);
                throw;
            }
        }

        public async Task<IEnumerable<Department>> GetAllDepartmentsAsync()
        {
            try
            {
                return await _context.Departments
                    .OrderBy(d => d.DeptName)
                    .ToListAsync();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving departments for student form");
                throw;
            }
        }
    }
} 