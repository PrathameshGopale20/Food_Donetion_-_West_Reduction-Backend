using Food_Backend.DTOs.Notification;

namespace Food_Backend.Interfaces
{
    public interface INotificationService
    {
        Task<List<NotificationResponseDto>> GetForUserAsync(int userId);
        Task CreateAsync(CreateNotificationRequestDto dto);
        Task MarkAllReadAsync(int userId);
        Task NotifyNearbyNgosForNewDonationAsync(int donationId);
        Task NotifyVolunteersOnAcceptAsync(int donationId, int ngoUserId);
        Task NotifyDonorAndNgoOnDeliveryAsync(int donationId);
        Task SendExpiryAlertsAsync();
    }
}
