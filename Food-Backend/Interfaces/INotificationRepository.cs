using Food_Backend.Models;

namespace Food_Backend.Interfaces
{
    public interface INotificationRepository
    {
        Task AddAsync(Notification notification);
        Task AddRangeAsync(IEnumerable<Notification> notifications);
        Task<List<Notification>> GetByUserIdAsync(int userId);
        Task<int> CountUnreadAsync(int userId);
        Task MarkAllReadAsync(int userId);
        Task<bool> ExistsUnreadAsync(int userId, string type, int relatedEntityId);
        Task SaveChangesAsync();
    }
}
