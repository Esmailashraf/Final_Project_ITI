using Microsoft.AspNetCore.Mvc;
using MVC_LAP2.Models;
using MVC_LAP2.Services;

namespace MVC_Lab.Controllers
{
    public class DepartmentController : Controller
    {
        private readonly IDepartmentService _departmentService;
        private readonly ILogger<DepartmentController> _logger;

        public DepartmentController(IDepartmentService departmentService, ILogger<DepartmentController> logger)
        {
            _departmentService = departmentService;
            _logger = logger;
        }

        public async Task<IActionResult> Index()
        {
            try
            {
                var departments = await _departmentService.GetAllDepartmentsAsync();
                return View(departments);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving departments");
                TempData["ErrorMessage"] = "An error occurred while loading departments.";
                return View(new List<Department>());
            }
        }

        public async Task<IActionResult> Details(int id)
        {
            try
            {
                var dept = await _departmentService.GetDepartmentWithStudentsAsync(id);
                
                if (dept == null)
                {
                    _logger.LogWarning("Department with ID {Id} not found", id);
                    return NotFound();
                }
                
                return View(dept);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving department details for ID {Id}", id);
                TempData["ErrorMessage"] = "An error occurred while loading department details.";
                return RedirectToAction(nameof(Index));
            }
        }

        public IActionResult Create()
        {
            return View(new Department());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("DeptName")] Department department)
        {
            try
            {
                if (ModelState.IsValid)
                {
                    // Check if department name already exists
                    if (await _departmentService.DepartmentNameExistsAsync(department.DeptName))
                    {
                        ModelState.AddModelError("DeptName", "A department with this name already exists.");
                        return View(department);
                    }

                    await _departmentService.CreateDepartmentAsync(department);
                    
                    TempData["SuccessMessage"] = $"Department '{department.DeptName}' created successfully!";
                    return RedirectToAction(nameof(Index));
                }
                
                _logger.LogWarning("Invalid model state for department creation: {Errors}", 
                    string.Join(", ", ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage)));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating department '{DeptName}'", department.DeptName);
                ModelState.AddModelError("", "An error occurred while saving the department. Please try again.");
            }
            
            return View(department);
        }

        public async Task<IActionResult> Edit(int id)
        {
            try
            {
                var dept = await _departmentService.GetDepartmentByIdAsync(id);
                if (dept == null)
                {
                    _logger.LogWarning("Department with ID {Id} not found for editing", id);
                    return NotFound();
                }
                
                return View(dept);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving department for editing with ID {Id}", id);
                TempData["ErrorMessage"] = "An error occurred while loading the department for editing.";
                return RedirectToAction(nameof(Index));
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,DeptName")] Department department)
        {
            if (id != department.Id)
            {
                return NotFound();
            }

            try
            {
                if (ModelState.IsValid)
                {
                    // Check if department name already exists (excluding current department)
                    if (await _departmentService.DepartmentNameExistsAsync(department.DeptName, id))
                    {
                        ModelState.AddModelError("DeptName", "A department with this name already exists.");
                        return View(department);
                    }

                    await _departmentService.UpdateDepartmentAsync(department);
                    
                    TempData["SuccessMessage"] = $"Department '{department.DeptName}' updated successfully!";
                    return RedirectToAction(nameof(Index));
                }
                
                _logger.LogWarning("Invalid model state for department update: {Errors}", 
                    string.Join(", ", ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage)));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating department '{DeptName}' with ID {Id}", department.DeptName, id);
                ModelState.AddModelError("", "An error occurred while updating the department. Please try again.");
            }
            
            return View(department);
        }

        public async Task<IActionResult> Delete(int id)
        {
            try
            {
                var success = await _departmentService.DeleteDepartmentAsync(id);
                
                if (!success)
                {
                    TempData["ErrorMessage"] = "Cannot delete department because it has associated students or was not found.";
                    return RedirectToAction(nameof(Index));
                }
                
                TempData["SuccessMessage"] = "Department deleted successfully!";
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error deleting department with ID {Id}", id);
                TempData["ErrorMessage"] = "An error occurred while deleting the department.";
                return RedirectToAction(nameof(Index));
            }
        }
    }
}
