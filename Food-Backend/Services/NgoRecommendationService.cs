using Food_Backend.DTOs.Ngo;
using Food_Backend.Interfaces;
using Food_Backend.Models;

namespace Food_Backend.Services
{
    public class NgoRecommendationService : INgoRecommendationService
    {
        public NgoRecommendationResponseDto Recommend(FoodDonation donation, List<NGOProfile> ngoProfiles)
        {
            if (ngoProfiles.Count == 0)
            {
                throw new InvalidOperationException("No NGO available for recommendation.");
            }

            NGOProfile? bestNgo = null;
            decimal bestScore = decimal.MinValue;
            decimal bestDistance = 0;

            foreach (var ngo in ngoProfiles)
            {
                var distance = DistanceInKm(donation.Latitude, donation.Longitude, ngo.Latitude, ngo.Longitude);
                var remainingCapacity = Math.Max(0, ngo.CapacityPerDayKg - ngo.CurrentLoadKg);
                var capacityScore = ngo.CapacityPerDayKg == 0 ? 0 : remainingCapacity / ngo.CapacityPerDayKg;
                var urgencyWeight = donation.UrgencyLevel switch
                {
                    UrgencyLevel.Critical => 1.0m,
                    UrgencyLevel.High => 0.8m,
                    UrgencyLevel.Medium => 0.6m,
                    _ => 0.4m
                };
                var distanceScore = Math.Max(0, 1 - (distance / 25));
                var totalScore = (urgencyWeight * 45) + (capacityScore * 35) + (distanceScore * 20);

                if (totalScore > bestScore)
                {
                    bestScore = totalScore;
                    bestNgo = ngo;
                    bestDistance = distance;
                }
            }

            if (bestNgo == null)
            {
                throw new InvalidOperationException("Unable to recommend NGO.");
            }

            var remaining = Math.Max(0, bestNgo.CapacityPerDayKg - bestNgo.CurrentLoadKg);
            return new NgoRecommendationResponseDto
            {
                NgoUserId = bestNgo.UserId,
                NgoName = bestNgo.User.FullName,
                DistanceKm = Math.Round(bestDistance, 2),
                RemainingCapacityKg = remaining,
                MatchScore = Math.Round(bestScore, 2),
                Reason = "Best match based on distance, urgency, and available NGO capacity."
            };
        }

        private static decimal DistanceInKm(decimal lat1, decimal lon1, decimal lat2, decimal lon2)
        {
            var dLat = DegreesToRadians((double)(lat2 - lat1));
            var dLon = DegreesToRadians((double)(lon2 - lon1));
            var a = Math.Pow(Math.Sin(dLat / 2), 2)
                + Math.Cos(DegreesToRadians((double)lat1))
                * Math.Cos(DegreesToRadians((double)lat2))
                * Math.Pow(Math.Sin(dLon / 2), 2);
            var c = 2 * Math.Atan2(Math.Sqrt(a), Math.Sqrt(1 - a));
            return (decimal)(6371 * c);
        }

        private static double DegreesToRadians(double degrees) => degrees * Math.PI / 180;
    }
}
