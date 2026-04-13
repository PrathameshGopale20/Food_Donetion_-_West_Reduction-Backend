using Food_Backend.Data;
using Food_Backend.Interfaces;
using Food_Backend.Models;
using Microsoft.EntityFrameworkCore;

namespace Food_Backend.Repositories
{
    public class ImpactMetricRepository : IImpactMetricRepository
    {
        private readonly ApplicationDbContext _context;

        public ImpactMetricRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task AddAsync(ImpactMetric metric)
        {
            _context.ImpactMetrics.Add(metric);
            await _context.SaveChangesAsync();
        }

        public async Task<(decimal totalFoodSavedKg, int numberOfDeliveries, int peopleServed)> GetDashboardTotalsAsync()
        {
            var totalFood = await _context.ImpactMetrics.SumAsync(x => (decimal?)x.FoodSavedKg) ?? 0;
            var deliveries = await _context.ImpactMetrics.CountAsync();
            var peopleServed = await _context.ImpactMetrics.SumAsync(x => (int?)x.PeopleServedApprox) ?? 0;
            return (totalFood, deliveries, peopleServed);
        }
    }
}
