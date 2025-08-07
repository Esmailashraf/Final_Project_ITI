using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using MVC_LAP2.Models;
using Microsoft.Data.SqlClient;

namespace MVC_LAP2.Services
{
    public class DepartmentService : IDepartmentService
    {
        private readonly AppDbContext _context;
        private readonly ILogger<DepartmentService> _logger;

        public DepartmentService(AppDbContext context, ILogger<DepartmentService> logger)
        {
            _context = context;
            _logger = logger;
        }

        public async Task<IEnumerable<Department>> GetAllDepartmentsAsync()
        {
            try
            {
                return await _context.Departments
                    .Include(d => d.Students)
                    .OrderBy(d => d.DeptName)
                    .ToListAsync();
            }
            catch (SqlException ex) when (ex.Message.Contains("Invalid column name 'Email'"))
            {
                _logger.LogWarning("Database schema is outdated. Email column missing from Students table.");
                _logger.LogInformation("Please run the SQL script in Migrations/AddEmailColumn.sql to fix this issue.");
                
                // Return departments without students to avoid the error
                return await _context.Departments
                    .OrderBy(d => d.DeptName)
                    .ToListAsync();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving all departments");
                throw;
            }
        }

        public async Task<Department?> GetDepartmentByIdAsync(int id)
        {
            try
            {
                return await _context.Departments.FindAsync(id);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving department with ID {Id}", id);
                throw;
            }
        }

        public async Task<Department?> GetDepartmentWithStudentsAsync(int id)
        {
            try
            {
                return await _context.Departments
                    .Include(d => d.Students)
                    .FirstOrDefaultAsync(d => d.Id == id);
            }
            catch (SqlException ex) when (ex.Message.Contains("Invalid column name 'Email'"))
            {
                _logger.LogWarning("Database schema is outdated. Email column missing from Students table.");
                _logger.LogInformation("Please run the SQL script in Migrations/AddEmailColumn.sql to fix this issue.");
                
                // Return department without students to avoid the error
                return await _context.Departments
                    .FirstOrDefaultAsync(d => d.Id == id);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving department with students for ID {Id}", id);
                throw;
            }
        }

        public async Task<Department> CreateDepartmentAsync(Department department)
        {
            try
            {
                _context.Departments.Add(department);
                await _context.SaveChangesAsync();
                
                _logger.LogInformation("Department '{DeptName}' created successfully with ID {Id}", 
                    department.DeptName, department.Id);
                
                return department;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating department '{DeptName}'", department.DeptName);
                throw;
            }
        }

        public async Task<Department> UpdateDepartmentAsync(Department department)
        {
            try
            {
                _context.Update(department);
                await _context.SaveChangesAsync();
                
                _logger.LogInformation("Department '{DeptName}' with ID {Id} updated successfully", 
                    department.DeptName, department.Id);
                
                return department;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating department '{DeptName}' with ID {Id}", 
                    department.DeptName, department.Id);
                throw;
            }
        }

        public async Task<bool> DeleteDepartmentAsync(int id)
        {
            try
            {
                var department = await _context.Departments
                    .Include(d => d.Students)
                    .FirstOrDefaultAsync(d => d.Id == id);

                if (department == null)
                {
                    _logger.LogWarning("Department with ID {Id} not found for deletion", id);
                    return false;
                }

                if (department.Students.Any())
                {
                    _logger.LogWarning("Cannot delete department '{DeptName}' with ID {Id} because it has {StudentCount} students", 
                        department.DeptName, id, department.Students.Count);
                    return false;
                }

                _context.Departments.Remove(department);
                await _context.SaveChangesAsync();
                
                _logger.LogInformation("Department '{DeptName}' with ID {Id} deleted successfully", 
                    department.DeptName, id);
                
                return true;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error deleting department with ID {Id}", id);
                throw;
            }
        }

        public async Task<bool> DepartmentExistsAsync(int id)
        {
            try
            {
                return await _context.Departments.AnyAsync(e => e.Id == id);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error checking if department with ID {Id} exists", id);
                throw;
            }
        }

        public async Task<bool> DepartmentNameExistsAsync(string name, int? excludeId = null)
        {
            try
            {
                var query = _context.Departments.Where(d => d.DeptName.ToLower() == name.ToLower());
                
                if (excludeId.HasValue)
                {
                    query = query.Where(d => d.Id != excludeId.Value);
                }
                
                return await query.AnyAsync();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error checking if department name '{Name}' exists", name);
                throw;
            }
        }
    }
} 