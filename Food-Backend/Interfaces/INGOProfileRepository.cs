using Food_Backend.Models;

namespace Food_Backend.Interfaces
{
    public interface INGOProfileRepository
    {
        Task<NGOProfile?> GetByUserIdAsync(int userId);
        Task<List<NGOProfile>> GetAllAsync();
        Task<List<NGOProfile>> GetNearbyAsync(decimal latitude, decimal longitude, decimal maxDistanceKm);
        Task AddAsync(NGOProfile profile);
        Task SaveChangesAsync();
    }
}
