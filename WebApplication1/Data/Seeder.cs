using WebApplication1.Models;

namespace WebApplication1.Data
{
    public class Seeder
    {
        public static void Seed()
        {
            using var context = new DBContext();

            // Departments
            if (!context.Departments.Any())
            {
                var dept1 = new Department { Name = "Math" };
                var dept2 = new Department { Name = "Physics" };
                var dept3 = new Department { Name = "Computer Science" };
                var dept4 = new Department { Name = "Biology" };

                context.Departments.AddRange(dept1, dept2, dept3, dept4);
                context.SaveChanges();
            }

            // Instructors
            if (!context.Instructors.Any())
            {
                var math = context.Departments.First(d => d.Name == "Math");
                var physics = context.Departments.First(d => d.Name == "Physics");
                var cs = context.Departments.First(d => d.Name == "Computer Science");
                var bio = context.Departments.First(d => d.Name == "Biology");

                var INS1 = new Instructor { Name = "Hany", Age = 40, Address = "Cairo", Salary = 10000, Degree = "PhD", DepartID = math.Id };
                var INS2 = new Instructor { Name = "Mona", Age = 37, Address = "Alex", Salary = 9200, Degree = "MSc", DepartID = math.Id };

                var INS3 = new Instructor { Name = "Shady", Age = 35, Address = "Giza", Salary = 9000, Degree = "MSc", DepartID = physics.Id };
                var INS4 = new Instructor { Name = "Tamer", Age = 42, Address = "Cairo", Salary = 11000, Degree = "PhD", DepartID = physics.Id };

                var INS5 = new Instructor { Name = "Ramy", Age = 45, Address = "Alex", Salary = 12000, Degree = "PhD", DepartID = cs.Id };
                var INS6 = new Instructor { Name = "Sara", Age = 33, Address = "Tanta", Salary = 8500, Degree = "MSc", DepartID = cs.Id };

                var INS7 = new Instructor { Name = "Sawy", Age = 38, Address = "Mansoura", Salary = 9500, Degree = "MSc", DepartID = bio.Id };
                var INS8 = new Instructor { Name = "Laila", Age = 41, Address = "Cairo", Salary = 10200, Degree = "PhD", DepartID = bio.Id };

                context.Instructors.AddRange(INS1, INS2, INS3, INS4, INS5, INS6, INS7, INS8);
                context.SaveChanges();

                // Assign managers
                math.Mngr = INS1.Id;
                physics.Mngr = INS3.Id;
                cs.Mngr = INS5.Id;
                bio.Mngr = INS7.Id;

                context.UpdateRange(math, physics, cs, bio);
                context.SaveChanges();
            }

            // Courses
            if (!context.Courses.Any())
            {
                var course1 = new Course { Name = "Algebra", Description = "Basic Algebra" };
                var course2 = new Course { Name = "Mechanics", Description = "Physics Mechanics" };
                var course3 = new Course { Name = "Data Structures", Description = "Learn about arrays, lists, trees, graphs" };
                var course4 = new Course { Name = "Genetics", Description = "Principles of genetics" };

                context.Courses.AddRange(course1, course2, course3, course4);
                context.SaveChanges();
            }

            // Students
            if (!context.Students.Any())
            {
                var math = context.Departments.First(d => d.Name == "Math");
                var physics = context.Departments.First(d => d.Name == "Physics");
                var cs = context.Departments.First(d => d.Name == "Computer Science");
                var bio = context.Departments.First(d => d.Name == "Biology");

                var s1 = new Student { Name = "Ahmed", Address = "Alex", Age = 20, Image = "stud1Image.png", DepartID = math.Id };
                var s2 = new Student { Name = "Omar", Address = "Cairo", Age = 21, Image = "stud2Image.png", DepartID = math.Id };
                var s3 = new Student { Name = "Yara", Address = "Mansoura", Age = 22, Image = "stud3Image.png", DepartID = math.Id };

                var s4 = new Student { Name = "Ali", Address = "Tanta", Age = 20, Image = "stud1Image.png", DepartID = physics.Id };
                var s5 = new Student { Name = "Salma", Address = "Cairo", Age = 23, Image = "stud2Image.png", DepartID = physics.Id };
                var s6 = new Student { Name = "Mostafa", Address = "Giza", Age = 24, Image = "stud3Image.png", DepartID = physics.Id };

                var s7 = new Student { Name = "Ibrahim", Address = "Alex", Age = 22, Image = "stud1Image.png", DepartID = cs.Id };
                var s8 = new Student { Name = "Mona", Address = "Luxor", Age = 21, Image = "stud2Image.png", DepartID = cs.Id };
                var s9 = new Student { Name = "Karim", Address = "Cairo", Age = 20, Image = "stud3Image.png", DepartID = cs.Id };

                var s10 = new Student { Name = "Hossam", Address = "Tanta", Age = 23, Image = "stud1Image.png", DepartID = bio.Id };
                var s11 = new Student { Name = "Aya", Address = "Alex", Age = 21, Image = "stud2Image.png", DepartID = bio.Id };
                var s12 = new Student { Name = "Noha", Address = "Cairo", Age = 22, Image = "stud3Image.png", DepartID = bio.Id };

                context.Students.AddRange(s1, s2, s3, s4, s5, s6, s7, s8, s9, s10, s11, s12);
                context.SaveChanges();
            }

            // Course_Instructors
            if (!context.Course_Instructors.Any())
            {
                var algebra = context.Courses.First(c => c.Name == "Algebra");
                var mechanics = context.Courses.First(c => c.Name == "Mechanics");
                var ds = context.Courses.First(c => c.Name == "Data Structures");
                var genetics = context.Courses.First(c => c.Name == "Genetics");

                var INS1 = context.Instructors.First(i => i.Name == "Hany");
                var INS3 = context.Instructors.First(i => i.Name == "Shady");
                var INS5 = context.Instructors.First(i => i.Name == "Ramy");
                var INS7 = context.Instructors.First(i => i.Name == "Sawy");

                var ci1 = new Course_Instructor { CourseNum = algebra.Num, InstructorId = INS1.Id, Hours = 30 };
                var ci2 = new Course_Instructor { CourseNum = mechanics.Num, InstructorId = INS3.Id, Hours = 25 };
                var ci3 = new Course_Instructor { CourseNum = ds.Num, InstructorId = INS5.Id, Hours = 40 };
                var ci4 = new Course_Instructor { CourseNum = genetics.Num, InstructorId = INS7.Id, Hours = 20 };

                context.Course_Instructors.AddRange(ci1, ci2, ci3, ci4);
                context.SaveChanges();
            }

            // Student_Courses
            if (!context.Student_Courses.Any())
            {
                var algebra = context.Courses.First(c => c.Name == "Algebra");
                var mechanics = context.Courses.First(c => c.Name == "Mechanics");
                var ds = context.Courses.First(c => c.Name == "Data Structures");
                var genetics = context.Courses.First(c => c.Name == "Genetics");

                var ahmed = context.Students.First(s => s.Name == "Ahmed");
                var ali = context.Students.First(s => s.Name == "Ali");
                var ibrahim = context.Students.First(s => s.Name == "Ibrahim");
                var hossam = context.Students.First(s => s.Name == "Hossam");

                var sc1 = new Student_Course { CourseId = algebra.Num, StudentId = ahmed.SSN, Grade = 90 };
                var sc2 = new Student_Course { CourseId = mechanics.Num, StudentId = ali.SSN, Grade = 85 };
                var sc3 = new Student_Course { CourseId = ds.Num, StudentId = ibrahim.SSN, Grade = 95 };
                var sc4 = new Student_Course { CourseId = genetics.Num, StudentId = hossam.SSN, Grade = 88 };

                context.Student_Courses.AddRange(sc1, sc2, sc3, sc4);
                context.SaveChanges();
            }
        }
    }
}
