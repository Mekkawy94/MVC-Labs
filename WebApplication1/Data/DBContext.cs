using Microsoft.Data;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using WebApplication1.Models;

namespace WebApplication1.Data
{
    public class DBContext : DbContext
    {
        public DbSet<Student> Students {  get; set; }
        public DbSet<Department> Departments { get; set; }
        public DbSet<Instructor> Instructors { get; set; }
        public DbSet<Course> Courses { get; set; }

        public DbSet<Course_Instructor> Course_Instructors {  get; set; }
        public DbSet<Student_Course> Student_Courses { get; set; }


        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer("Data Source=DESKTOP-MF77GVM\\SQLEXPRESS;Initial Catalog=WebApplication1_DB;Integrated Security=True;Encrypt=True;Trust Server Certificate=True");
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // Course_Instructor Relations
            modelBuilder.Entity<Course_Instructor>().HasKey(ci => new { ci.InstructorId, ci.CourseNum });
            modelBuilder.Entity<Course_Instructor>().HasOne(ci => ci.Course).WithMany(ci => ci.Course_Instructors).HasForeignKey(ci => ci.CourseNum);
            modelBuilder.Entity<Course_Instructor>().HasOne(ci => ci.Instructor).WithMany(i => i.Course_Instructors).HasForeignKey(ci => ci.InstructorId);


            // Student_Course Relations
            modelBuilder.Entity<Student_Course>().HasKey(sc => new { sc.StudentId, sc.CourseId });
            modelBuilder.Entity<Student_Course>().HasOne(sc => sc.Student).WithMany(s => s.Student_Courses).HasForeignKey(sc => sc.StudentId);
            modelBuilder.Entity<Student_Course>().HasOne(sc => sc.Course).WithMany(c => c.Student_Courses).HasForeignKey(sc => sc.CourseId);


            modelBuilder.Entity<Department>()
                .HasOne(d => d.Manager)
                .WithOne(m => m.ManagedDepartment)
                .HasForeignKey<Department>(d => d.Mngr);

            modelBuilder.Entity<Instructor>()
                .HasOne(i => i.Department)
                .WithMany(d => d.Instructors)
                .HasForeignKey(i => i.DepartID);

            base.OnModelCreating(modelBuilder);
        }

            
        
    }
}
