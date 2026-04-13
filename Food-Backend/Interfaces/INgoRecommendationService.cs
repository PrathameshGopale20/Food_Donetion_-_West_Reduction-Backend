using Food_Backend.DTOs.Ngo;
using Food_Backend.Models;

namespace Food_Backend.Interfaces
{
    public interface INgoRecommendationService
    {
        NgoRecommendationResponseDto Recommend(FoodDonation donation, List<NGOProfile> ngoProfiles);
    }
}
