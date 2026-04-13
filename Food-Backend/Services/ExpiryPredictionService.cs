using Food_Backend.Interfaces;
using Food_Backend.Models;

namespace Food_Backend.Services
{
    public class ExpiryPredictionService : IExpiryPredictionService
    {
        public (DateTime expiresAtUtc, UrgencyLevel urgencyLevel) Predict(string foodType, decimal temperatureCelsius)
        {
            var estimatedHours = GetBaseShelfHours(foodType);

            if (temperatureCelsius >= 35) estimatedHours *= 0.35m;
            else if (temperatureCelsius >= 30) estimatedHours *= 0.45m;
            else if (temperatureCelsius >= 25) estimatedHours *= 0.60m;
            else if (temperatureCelsius >= 20) estimatedHours *= 0.80m;

            estimatedHours = Math.Max(1, estimatedHours);
            var expiresAt = DateTime.UtcNow.AddHours((double)estimatedHours);
            var urgency = GetUrgency(estimatedHours);
            return (expiresAt, urgency);
        }

        private static decimal GetBaseShelfHours(string foodType)
        {
            return foodType.Trim().ToLower() switch
            {
                "cooked" => 8,
                "dairy" => 6,
                "bakery" => 18,
                "raw" => 12,
                "packaged" => 24,
                _ => 10
            };
        }

        private static UrgencyLevel GetUrgency(decimal estimatedHours)
        {
            if (estimatedHours <= 2) return UrgencyLevel.Critical;
            if (estimatedHours <= 6) return UrgencyLevel.High;
            if (estimatedHours <= 12) return UrgencyLevel.Medium;
            return UrgencyLevel.Low;
        }
    }
}
