using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace WebApplication1.Models
{
    public class Department
    {
        [Key]
        public int Id { get; set; }
        public string Name { get; set; }

        [ForeignKey(nameof(Manager))]
        public int? Mngr { get; set; }
        public Instructor Manager { get; set; }
        public ICollection<Instructor> Instructors { get; set; } = new List<Instructor>();

        public ICollection<Student> Students { get; set; } = new List<Student>();
    }

    
}
