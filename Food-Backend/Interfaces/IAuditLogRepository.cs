using Food_Backend.Models;

namespace Food_Backend.Interfaces
{
    public interface IAuditLogRepository
    {
        Task AddAsync(AuditLog log);
        Task<List<AuditLog>> GetFilteredAsync(DateTime? fromUtc, DateTime? toUtc, string? action, int take = 500);
    }
}
