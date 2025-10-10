using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using WebApplication1.Models;

namespace WebApplication1.Configurations
{
    public class CourseStudentConfiguration : IEntityTypeConfiguration<CourseStudent>
    {
        public void Configure(EntityTypeBuilder<CourseStudent> builder)
        {
            builder.HasKey(cs => new { cs.StdId, cs.CrsId });

            builder.HasOne(cs => cs.Student)
                   .WithMany(s => s.CourseStudents)
                   .HasForeignKey(cs => cs.StdId);
            builder.HasOne(cs => cs.Course)
                   .WithMany(c => c.CourseStudents)
                   .HasForeignKey(cs => cs.CrsId);
        }
    }
}
