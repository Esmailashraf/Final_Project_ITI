using System.ComponentModel.DataAnnotations;

namespace MVC_LAP2.Models
{
    public class Department
    {
        public int Id { get; set; }
        
        [Required(ErrorMessage = "Department name is required")]
        [StringLength(100, MinimumLength = 2, ErrorMessage = "Department name must be between 2 and 100 characters")]
        [Display(Name = "Department Name")]
        public string DeptName { get; set; } = string.Empty;
        
        public virtual ICollection<Student> Students { get; set; } = new List<Student>();
    }
}
