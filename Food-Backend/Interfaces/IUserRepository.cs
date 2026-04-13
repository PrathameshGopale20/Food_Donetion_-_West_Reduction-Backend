using Food_Backend.Models;

namespace Food_Backend.Interfaces
{
    public interface IUserRepository
    {
        Task<User?> GetByEmailAsync(string email);
        Task<User?> GetByIdAsync(int id);
        Task<List<User>> GetByRoleAsync(UserRole role);
        Task AddAsync(User user);
        Task SaveChangesAsync();
    }
}
