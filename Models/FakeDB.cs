namespace MVC_LAP2.Models
{
    public class FakeDB
    {
        public static List<Student> Students = new List<Student>
        {
            new Student{ Id=1, Name="Ahmed", Address="Cairo", Age=20 },
            new Student{ Id=2, Name="Mona", Address="Alex", Age=22 }
        };

        public static List<Department> Departments = new List<Department>
        {
            new Department{ Id=1, DeptName="Computer Science"},
            new Department{ Id=2, DeptName="Information Technology"}
        };
    }
}
