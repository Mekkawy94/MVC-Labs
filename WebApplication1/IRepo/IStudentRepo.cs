using WebApplication1.Context;
using WebApplication1.Models;

namespace WebApplication1.IRepo
{
    public interface IStudentRepo
    {
        Task<ICollection<Student>> GetAllAsync();
        Task<Student?> GetByIdAsync(int id);
        Task<Student?> GetByIdWithDeptAsync(int id);
        Task AddAsync(Student student);
        Task EditAsync(Student student);
        Task DeleteAsync(int id);
        Task SaveAsync();
    }
}
