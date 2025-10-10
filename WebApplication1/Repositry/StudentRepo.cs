using Microsoft.EntityFrameworkCore;
using WebApplication1.Context;
using WebApplication1.IRepo;
using WebApplication1.Models;

namespace WebApplication1.Repositry
{
    public class StudentRepo : IStudentRepo
    {
        private readonly MVCLabs_CenterContext _db;
        public StudentRepo(MVCLabs_CenterContext db) => _db = db;

        public async Task<ICollection<Student>> GetAllAsync() =>
            await _db.Students.Include(d => d.Department).Include(c => c.CourseStudents).ThenInclude(cs => cs.Course).ToListAsync();

        public async Task<Student?> GetByIdAsync(int id) => await _db.Students.FindAsync(id);

        public async Task<Student?> GetByIdWithDeptAsync(int id) =>
            await _db.Students.Include(d => d.Department).FirstOrDefaultAsync(i => i.ID == id);

        public async Task AddAsync(Student student) { _db.Add(student); await SaveAsync(); }
        public async Task EditAsync(Student student) { _db.Update(student); await SaveAsync(); }
        public async Task DeleteAsync(int id)
        {
            var std = await GetByIdAsync(id);
            if (std != null)
            {
                _db.Remove(std);
                await SaveAsync();
            }
        }
        public async Task SaveAsync() => await _db.SaveChangesAsync();
    }
}
