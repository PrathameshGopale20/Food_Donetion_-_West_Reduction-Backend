using Food_Backend.Data;
using Food_Backend.Interfaces;
using Food_Backend.Models;
using Microsoft.EntityFrameworkCore;

namespace Food_Backend.Repositories
{
    public class NGOProfileRepository : INGOProfileRepository
    {
        private readonly ApplicationDbContext _context;

        public NGOProfileRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<NGOProfile?> GetByUserIdAsync(int userId)
        {
            return await _context.NGOProfiles.Include(x => x.User).FirstOrDefaultAsync(x => x.UserId == userId);
        }

        public async Task<List<NGOProfile>> GetAllAsync()
        {
            return await _context.NGOProfiles.Include(x => x.User).ToListAsync();
        }

        public async Task<List<NGOProfile>> GetNearbyAsync(decimal latitude, decimal longitude, decimal maxDistanceKm)
        {
            var all = await _context.NGOProfiles.Include(x => x.User).ToListAsync();
            return all.Where(x => DistanceInKm(latitude, longitude, x.Latitude, x.Longitude) <= maxDistanceKm).ToList();
        }

        public async Task AddAsync(NGOProfile profile)
        {
            _context.NGOProfiles.Add(profile);
            await _context.SaveChangesAsync();
        }

        public async Task SaveChangesAsync()
        {
            await _context.SaveChangesAsync();
        }

        private static decimal DistanceInKm(decimal lat1, decimal lon1, decimal lat2, decimal lon2)
        {
            var dLat = DegreesToRadians((double)(lat2 - lat1));
            var dLon = DegreesToRadians((double)(lon2 - lon1));
            var a = Math.Pow(Math.Sin(dLat / 2), 2)
                + Math.Cos(DegreesToRadians((double)lat1))
                * Math.Cos(DegreesToRadians((double)lat2))
                * Math.Pow(Math.Sin(dLon / 2), 2);
            var c = 2 * Math.Atan2(Math.Sqrt(a), Math.Sqrt(1 - a));
            return (decimal)(6371 * c);
        }

        private static double DegreesToRadians(double degrees) => degrees * Math.PI / 180;
    }
}
