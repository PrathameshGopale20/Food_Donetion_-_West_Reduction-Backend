using Food_Backend.DTOs.Analytics;

namespace Food_Backend.Interfaces
{
    public interface IAnalyticsService
    {
        Task<AnalyticsDashboardDto> GetDashboardAsync();
    }
}
