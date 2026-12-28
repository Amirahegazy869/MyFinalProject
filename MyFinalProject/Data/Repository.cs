using Microsoft.EntityFrameworkCore;
using MyFinalProject.Context;
using MyFinalProject.Models;
namespace MyFinalProject.Data
{
    public class Repository<T> : IRepository<T> where T : class
    {
        protected readonly AppDbcontext _context;
        protected readonly DbSet<T> _Set;
        public Repository(AppDbcontext context) //encapsulate the context and set in the constructor
        {
            _context  =context;
            _Set = context.Set<T>();
        }
        public async Task<List<T>> GetAllAsync()=> await _Set.ToListAsync();
        public async Task<T?> GetByIdAsync(int id) => await _Set.FindAsync(id); 
        public async Task AddAsync(T entity) => await _Set.AddAsync(entity);
        public void Remove(T entity) => _Set.Remove(entity);
        public async Task<int> SaveChangesAsync() => await _context.SaveChangesAsync(); 
      



    }
}
