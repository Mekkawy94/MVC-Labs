using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace WebApplication1.Models
{
    public class Instructor
    {
        [Key]
        public int Id { get; set; }
        public string Name { get; set; }
        public int Age { get; set; }
        public string Address { get; set; }
        public decimal Salary { get; set; }
        public string Degree { get; set; }

        [ForeignKey(nameof(Department))]
        public int? DepartID { get; set; }
        public Department Department { get; set; }
        public Department ManagedDepartment { get; set; }

        public ICollection<Course_Instructor> Course_Instructors { get; set; } = new List<Course_Instructor>();


    }
}
