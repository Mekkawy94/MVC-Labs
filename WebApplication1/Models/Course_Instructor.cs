using Microsoft.EntityFrameworkCore.Metadata.Internal;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace WebApplication1.Models
{
    public class Course_Instructor
    {
        public int CourseNum { get; set; }

        public int InstructorId { get; set; }

        public int Hours { get; set; }

        public Course Course { get; set; }

        public Instructor Instructor { get; set; }
    }
}
