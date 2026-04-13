using Food_Backend.Data;
using Food_Backend.Interfaces;
using Food_Backend.Models;
using Microsoft.EntityFrameworkCore;

namespace Food_Backend.Repositories
{
    public class UserRepository : IUserRepository
    {
        private readonly ApplicationDbContext _context;

        public UserRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<User?> GetByEmailAsync(string email)
        {
            if (string.IsNullOrWhiteSpace(email))
            {
                return null;
            }

            var normalizedEmail = email.Trim().ToLowerInvariant();

            return await _context.Users.FirstOrDefaultAsync(
                x => x.Email.ToLower() == normalizedEmail
            );
        }

        public async Task<User?> GetByIdAsync(int id)
        {
            return await _context.Users.FirstOrDefaultAsync(x => x.Id == id);
        }

        public async Task<List<User>> GetByRoleAsync(UserRole role)
        {
            return await _context.Users.Where(x => x.Role == role).ToListAsync();
        }

        public async Task AddAsync(User user)
        {
            _context.Users.Add(user);
            await _context.SaveChangesAsync();
        }

        public async Task SaveChangesAsync()
        {
            await _context.SaveChangesAsync();
        }
    }
}
