using Microsoft.EntityFrameworkCore;
using WebApplication1.Context;
using WebApplication1.IGenericRepo;

namespace WebApplication1.GenericRepo
{

    public class GenericRepository<T> : IGenericRepository<T> where T : class
    {
        protected readonly MVCLabs_CenterContext _context;
        protected readonly DbSet<T> _table;

        public GenericRepository(MVCLabs_CenterContext context)
        {
            _context = context;
            _table = _context.Set<T>();
        }

        public virtual async Task<ICollection<T>> GetAllAsync() => await _table.ToListAsync();
        public virtual async Task<T?> GetByIdAsync(int id) => await _table.FindAsync(id);
        public virtual async Task AddAsync(T entity) { _table.Add(entity); await SaveAsync(); }
        public virtual async Task UpdateAsync(T entity) { _table.Update(entity); await SaveAsync(); }
        public virtual async Task DeleteAsync(int id)
        {
            var entity = await GetByIdAsync(id);
            if (entity != null)
            {
                _table.Remove(entity);
                await SaveAsync();
            }
        }
        public virtual async Task SaveAsync() => await _context.SaveChangesAsync();
    }
}
