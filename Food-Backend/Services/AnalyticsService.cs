using Food_Backend.DTOs.Analytics;
using Food_Backend.Interfaces;

namespace Food_Backend.Services
{
    public class AnalyticsService : IAnalyticsService
    {
        private readonly IImpactMetricRepository _impactMetricRepository;

        public AnalyticsService(IImpactMetricRepository impactMetricRepository)
        {
            _impactMetricRepository = impactMetricRepository;
        }

        public async Task<AnalyticsDashboardDto> GetDashboardAsync()
        {
            var totals = await _impactMetricRepository.GetDashboardTotalsAsync();
            return new AnalyticsDashboardDto
            {
                TotalFoodSavedKg = totals.totalFoodSavedKg,
                NumberOfDeliveries = totals.numberOfDeliveries,
                PeopleServedApprox = totals.peopleServed
            };
        }
    }
}
