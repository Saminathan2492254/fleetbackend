using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using UserService.Models;

namespace UserService.Repository
{
    

    public class UserRepository : IUserRepository
    {
        private readonly UserDbContext _context; // Replace with your actual UserDbContext

        public UserRepository(UserDbContext context) => _context = context;

        public async Task<User?> GetByIdAsync(int id) => await _context.Set<User>().FindAsync(id);

        public async Task<User?> GetByUsernameAsync(string Email) =>
            await _context.Set<User>().FirstOrDefaultAsync(u => u.Email_Id == Email);

        public async Task<User?> GetByRole(string role) =>
            await _context.Set<User>().FirstOrDefaultAsync(u => u.Role == role);

        public async Task<IEnumerable<User>> GetAllAsync() => await _context.Set<User>().ToListAsync();

        public async Task<User> CreateAsync(User user)
        {
            await _context.Set<User>().AddAsync(user);
            await _context.SaveChangesAsync();
            return user;
        }

        public async Task<bool> UpdateAsync(User user)
        {
            _context.Set<User>().Update(user);
            return await _context.SaveChangesAsync() > 0;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var user = await GetByIdAsync(id);
            if (user == null) return false;
            _context.Set<User>().Remove(user);
            return await _context.SaveChangesAsync() > 0;
        }


        
    }
}