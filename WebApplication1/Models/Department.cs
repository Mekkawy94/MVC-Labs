using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace WebApplication1.Models
{
    public class Department
    {
        public int Id { get; set; }

        public string Name { get; set; }
        public string? Manger { get; set; }

        public string Location { get; set; }
        public virtual List<Student> Students { get; set; } = new List<Student>();

        public virtual List<Instructor> Instructors { get; set; } = new List<Instructor>();

    }
}
