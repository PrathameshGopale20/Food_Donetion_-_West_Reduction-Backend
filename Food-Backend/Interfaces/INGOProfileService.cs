using Food_Backend.DTOs.Ngo;

namespace Food_Backend.Interfaces
{
    public interface INGOProfileService
    {
        Task CreateProfileAsync(CreateNgoProfileRequestDto request);
        Task<List<NgoProfileResponseDto>> GetAllAsync();
    }
}
