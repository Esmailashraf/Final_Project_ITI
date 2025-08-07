using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using MVC_LAP2.Models;
using MVC_LAP2.Services;

namespace MVC_LAP2.Controllers
{
    public class StudentController : Controller
    {
        private readonly IStudentService _studentService;
        private readonly ILogger<StudentController> _logger;

        public StudentController(IStudentService studentService, ILogger<StudentController> logger)
        {
            _studentService = studentService;
            _logger = logger;
        }

        public async Task<IActionResult> Index()
        {
            try
            {
                var students = await _studentService.GetAllStudentsAsync();
                return View(students);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving students");
                TempData["ErrorMessage"] = "An error occurred while loading students.";
                return View(new List<Student>());
            }
        }

        public async Task<IActionResult> Details(int id)
        {
            var student = await _studentService.GetStudentWithDepartmentAsync(id);
            if (student == null)
                return NotFound();

            return View(student);
        }

        // ✅ Create GET
        public async Task<IActionResult> Create()
        {
            ViewBag.Departments = new SelectList(await _studentService.GetAllDepartmentsAsync(), "Id", "DeptName");
            return View(new Student());
        }

        // ✅ Create POST
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(IFormCollection form)
        {
            // Log raw form data
            _logger.LogInformation("Raw form data:");
            foreach (var key in Request.Form.Keys)
            {
                _logger.LogInformation("Form[{Key}] = {Value}", key, Request.Form[key]);
            }
            
            // Manual form data binding to bypass all validation
            var name = Request.Form["Name"].ToString() ?? "";
            var ageStr = Request.Form["Age"].ToString() ?? "";
            var email = Request.Form["Email"].ToString() ?? "";
            var address = Request.Form["Address"].ToString() ?? "";
            var deptIdStr = Request.Form["DepartmentId"].ToString() ?? "";
            
            _logger.LogInformation("Manual binding - Name: '{Name}', Age: '{Age}', Email: '{Email}', Address: '{Address}', DepartmentId: '{DepartmentId}'", 
                name, ageStr, email, address, deptIdStr);
            
            // Parse values manually
            var studentToCreate = new Student
            {
                Name = name,
                Email = email,
                Address = address,
                Age = int.TryParse(ageStr, out int age) ? age : 0,
                DepartmentId = int.TryParse(deptIdStr, out int deptId) ? deptId : 0
            };
            
            _logger.LogInformation("Parsed student - Name: '{Name}', Age: {Age}, DepartmentId: {DepartmentId}", 
                studentToCreate.Name, studentToCreate.Age, studentToCreate.DepartmentId);
            
            // Simple validation - just check if we have the basics
            if (!string.IsNullOrEmpty(studentToCreate.Name) && studentToCreate.DepartmentId > 0)
            {
                try
                {
                    await _studentService.CreateStudentAsync(studentToCreate);
                    TempData["SuccessMessage"] = $"Student '{studentToCreate.Name}' created successfully!";
                    return RedirectToAction(nameof(Index));
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Error creating student");
                    TempData["ErrorMessage"] = "An error occurred while creating the student. Please try again.";
                }
            }
            else
            {
                TempData["ErrorMessage"] = "Please provide a name and select a department.";
            }

            // Reload departments
            ViewBag.Departments = new SelectList(await _studentService.GetAllDepartmentsAsync(), "Id", "DeptName", studentToCreate.DepartmentId);
            return View(studentToCreate);
        }

        // ✅ Edit GET
        public async Task<IActionResult> Edit(int id)
        {
            var student = await _studentService.GetStudentByIdAsync(id);
            if (student == null)
                return NotFound();

            ViewBag.Departments = new SelectList(await _studentService.GetAllDepartmentsAsync(), "Id", "DeptName", student.DepartmentId);
            return View(student);
        }

        // ✅ Edit POST
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Student student)
        {
            if (id != student.Id) return NotFound();

            if (ModelState.IsValid)
            {
                await _studentService.UpdateStudentAsync(student);
                TempData["SuccessMessage"] = $"Student '{student.Name}' updated successfully!";
                return RedirectToAction(nameof(Index));
            }

            ViewBag.Departments = new SelectList(await _studentService.GetAllDepartmentsAsync(), "Id", "DeptName", student.DepartmentId);
            return View(student);
        }

        // ✅ Delete
        public async Task<IActionResult> Delete(int id)
        {
            var success = await _studentService.DeleteStudentAsync(id);
            TempData["SuccessMessage"] = success ? "Student deleted successfully!" : "Student not found!";
            return RedirectToAction(nameof(Index));
        }
    }
}
