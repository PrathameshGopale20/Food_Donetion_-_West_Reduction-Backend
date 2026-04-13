namespace Food_Backend.Interfaces
{
    public interface IImpactMetricRepository
    {
        Task AddAsync(Models.ImpactMetric metric);
        Task<(decimal totalFoodSavedKg, int numberOfDeliveries, int peopleServed)> GetDashboardTotalsAsync();
    }
}
