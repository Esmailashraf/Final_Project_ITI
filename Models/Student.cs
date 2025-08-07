using System.ComponentModel.DataAnnotations;

namespace MVC_LAP2.Models
{
    public class Student
    {
        public int Id { get; set; }
        
        [Display(Name = "Student Name")]
        public string Name { get; set; } = string.Empty;
        
        [Display(Name = "Address")]
        public string? Address { get; set; }
        
        [Display(Name = "Age")]
        public int Age { get; set; }
        
        [Display(Name = "Email Address")]
        public string? Email { get; set; }
        
        [Display(Name = "Department")]
        public int DepartmentId { get; set; }

        public virtual Department Department { get; set; } = null!;
    }
}
