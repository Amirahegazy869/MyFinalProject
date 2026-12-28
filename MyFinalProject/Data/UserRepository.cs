using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;
using MyFinalProject.Context;
using MyFinalProject.Models;
namespace MyFinalProject.Data
{
    public interface IUserRepository : IRepository<User>
    {

        Task<User?> GetByEmailAsync(string email);
        Task<User?> AddAsync(int id);
    }
    public class UserRepository : Repository<User>, IUserRepository
    {
        public UserRepository(AppDbcontext context) : base(context) { }

        public async Task<User?> GetByEmailAsync(string email) =>
        await _context.Users.FirstOrDefaultAsync(u => u.Email == email);
        public async Task<User?> AddAsync(int id)
        {
            var user = await _context.Users.FindAsync(id);
            if (user != null)
            {
                _context.Users.Remove(user);
                await _context.SaveChangesAsync();
            }
            return user;
        }

    }

}
    

   

