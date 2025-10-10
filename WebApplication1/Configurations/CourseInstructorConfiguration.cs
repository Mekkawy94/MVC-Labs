using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using WebApplication1.Models;

namespace WebApplication1.Configurations
{
    public class CourseInstructorConfiguration : IEntityTypeConfiguration<CourseInstructor>
    {
        public void Configure(EntityTypeBuilder<CourseInstructor> builder)
        {
            builder.HasKey(ci => new { ci.InsId, ci.CrsId });
            builder.HasOne(ci => ci.Instructor)
                   .WithMany(i => i.CourseInstructors)
                   .HasForeignKey(ci => ci.InsId);
            builder.HasOne(ci => ci.Course)
                   .WithMany(c => c.CourseInstructors)
                   .HasForeignKey(ci => ci.CrsId);
        }
    }
}
