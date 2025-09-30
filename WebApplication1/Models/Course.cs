using System.ComponentModel.DataAnnotations;

namespace WebApplication1.Models
{
    public class Course
    {
        [Key]
        public int Num { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public ICollection<Student_Course> Student_Courses { get; set; } = new List<Student_Course>();
        public ICollection<Course_Instructor> Course_Instructors { get; set; } = new List<Course_Instructor>();

    }
}
