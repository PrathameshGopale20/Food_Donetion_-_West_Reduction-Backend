using Food_Backend.DTOs.Donation;
using Food_Backend.DTOs.Ngo;
using Food_Backend.DTOs.Volunteer;

namespace Food_Backend.Interfaces
{
    public interface IFoodDonationService
    {
        Task<FoodDonationResponseDto> AddFoodAsync(AddFoodDonationRequestDto request, int donorUserId);
        Task<List<FoodDonationResponseDto>> GetAvailableFoodAsync();
        Task<List<FoodDonationResponseDto>> GetDonationsByDonorAsync(int donorUserId);
        Task<List<FoodDonationResponseDto>> GetAcceptedFoodByNgoAsync(int ngoId);
        Task<NgoRecommendationResponseDto> GetRecommendedNgoAsync(int donationId);
        Task AcceptFoodAsync(int donationId, int ngoUserId);
        Task AssignVolunteerAsync(int donationId, AssignVolunteerRequestDto request);
        Task UpdateDeliveryStatusAsync(int donationId, UpdateDeliveryStatusRequestDto request);
        Task<List<VolunteerTaskResponseDto>> GetVolunteerTasksAsync(int volunteerUserId);
        Task<List<FoodDonationResponseDto>> GetVolunteerActiveFoodBoardAsync(int volunteerUserId);
    }
}
