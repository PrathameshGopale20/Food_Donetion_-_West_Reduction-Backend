using Food_Backend.Data;
using Food_Backend.Interfaces;
using Food_Backend.Models;
using Microsoft.EntityFrameworkCore;

namespace Food_Backend.Repositories
{
    public class AuditLogRepository : IAuditLogRepository
    {
        private readonly ApplicationDbContext _context;

        public AuditLogRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task AddAsync(AuditLog log)
        {
            _context.AuditLogs.Add(log);
            await _context.SaveChangesAsync();
        }

        public async Task<List<AuditLog>> GetFilteredAsync(DateTime? fromUtc, DateTime? toUtc, string? action, int take = 500)
        {
            var query = _context.AuditLogs
                .AsNoTracking()
                .Include(x => x.User)
                .AsQueryable();

            if (fromUtc.HasValue)
            {
                query = query.Where(x => x.TimestampUtc >= fromUtc.Value);
            }

            if (toUtc.HasValue)
            {
                query = query.Where(x => x.TimestampUtc <= toUtc.Value);
            }

            if (!string.IsNullOrWhiteSpace(action))
            {
                query = query.Where(x => x.Action == action);
            }

            return await query
                .OrderByDescending(x => x.TimestampUtc)
                .Take(take)
                .ToListAsync();
        }
    }
}
