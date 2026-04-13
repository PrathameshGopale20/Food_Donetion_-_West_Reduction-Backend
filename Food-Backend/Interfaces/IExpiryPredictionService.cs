using Food_Backend.Models;

namespace Food_Backend.Interfaces
{
    public interface IExpiryPredictionService
    {
        (DateTime expiresAtUtc, UrgencyLevel urgencyLevel) Predict(string foodType, decimal temperatureCelsius);
    }
}
