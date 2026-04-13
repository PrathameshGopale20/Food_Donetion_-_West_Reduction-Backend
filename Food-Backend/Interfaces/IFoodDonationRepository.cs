using Food_Backend.Models;

namespace Food_Backend.Interfaces
{
    public interface IFoodDonationRepository
    {
        Task AddAsync(FoodDonation donation);
        Task<FoodDonation?> GetByIdAsync(int id);
        Task<List<FoodDonation>> GetAvailableAsync();
        Task<List<FoodDonation>> GetActiveFoodBoardAsync();
        Task<List<FoodDonation>> GetByDonorIdAsync(int donorUserId);
        Task<List<FoodDonation>> GetAcceptedByNgoAsync(int ngoId);
        Task<List<FoodDonation>> GetByVolunteerIdAsync(int volunteerUserId);
        Task<List<FoodDonation>> GetDashboardDonationsAsync(DateTime? fromUtc, DateTime? toUtc, DonationStatus? status, string? location);
        Task<List<FoodDonation>> GetUrgentFoodAsync(DateTime? fromUtc, DateTime? toUtc, string? location);
        Task<Dictionary<DateTime, int>> GetDailyDonationsAsync(DateTime fromUtc, DateTime toUtc);
        Task<Dictionary<DateTime, int>> GetDailyDeliveriesAsync(DateTime fromUtc, DateTime toUtc);
        Task<VolunteerAssignment?> GetAssignmentByFoodDonationIdAsync(int donationId);
        Task<int> CountDonationsAsync();
        Task<int> CountDeliveriesAsync();
        Task SaveChangesAsync();
    }
}
