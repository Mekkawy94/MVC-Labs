using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace WebApplication1.Models
{
    public class Student
    {
        [Key]
        public int SSN { get; set; }
        [MinLength(3), MaxLength(20)]
        public string Name { get; set; }
        [MinLength(3),MaxLength(20)]
        public string Address { get; set; }
        public int Age { get; set; }
        public string? Image { get; set; }

        [ForeignKey(nameof(Department))]
        public int? DepartID { get; set; }
        public Department Department { get; set; }
        public ICollection<Student_Course> Student_Courses { get; set; } = new List<Student_Course>();


    }
}
