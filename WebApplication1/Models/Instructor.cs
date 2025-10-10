using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace WebApplication1.Models
{
    public class Instructor
    {
        public int ID { get; set; }
        public string Name { get; set; }
        public string? Address { get; set; }
        public string? Salary { get; set; }
        public string? Age { get; set; }

        public int? DeptId { get; set; }
        public virtual Department Department { get; set; }

        public virtual List<CourseInstructor> CourseInstructors { get; set; } = new List<CourseInstructor>();

    }
}
