using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using WebApplication1.Models;

namespace WebApplication1.Configurations
{
    public class CourseConfiguration : IEntityTypeConfiguration<Course>
    {
        public void Configure(EntityTypeBuilder<Course> builder)
        {
            builder.HasKey(c => c.Num);

            builder.Property(c => c.Name)
                   .IsRequired()
                   .HasMaxLength(20);

            builder.Property(c => c.Topic)
                   .IsRequired()
                   .HasMaxLength(20);

            builder.Property(c => c.Degree)
                   .IsRequired();

            builder.Property(c => c.MinDegree)
                   .IsRequired();


        }
    }
}
