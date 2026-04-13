using Food_Backend.DTOs.Admin;

namespace Food_Backend.Interfaces
{
    public interface IAdminService
    {
        Task<AdminDashboardResponseDto> GetDashboardAsync(AdminDashboardQueryDto query);
        Task<AdminAnalyticsResponseDto> GetAnalyticsAsync(AdminDashboardQueryDto query);
        Task<List<UrgentFoodResponseDto>> GetUrgentFoodAsync(AdminDashboardQueryDto query);
    }
}
