using Microsoft.EntityFrameworkCore;
using StudentManagement.Data;
using StudentManagement.Models;
using StudentManagement.Repositories.Interfaces;

namespace StudentManagement.Repositories
{
    public class UserRepository(AppDbContext context) : IUserRepository
    {
        public async Task<User?> GetByUsernameAsync(string username)
            => await context.Users
                .FirstOrDefaultAsync(u => u.Username.ToLower() == username.ToLower());

        public async Task<User?> GetByIdAsync(int id)
            => await context.Users.FindAsync(id);

        // Added GetByEmailAsync
        public async Task<User?> GetByEmailAsync(string email)
            => await context.Users
                .FirstOrDefaultAsync(u => u.Email.ToLower() == email.ToLower());

        public async Task<User> CreateAsync(User user)
        {
            context.Users.Add(user);
            await context.SaveChangesAsync();
            return user;
        }

        public async Task<bool> UsernameExistsAsync(string username)
            => await context.Users
                .AnyAsync(u => u.Username.ToLower() == username.ToLower());

        // Added GetAllAsync
        public async Task<IEnumerable<User>> GetAllAsync()
            => await context.Users.ToListAsync();

        // Fixed: return type changed from Task<bool> to Task to match IUserRepository
        public async Task DeleteAsync(int id)
        {
            var user = await context.Users.FindAsync(id);
            if (user != null)
            {
                context.Users.Remove(user);
                await context.SaveChangesAsync();
            }
        }
    }
}