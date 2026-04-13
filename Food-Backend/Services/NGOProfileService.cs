using Food_Backend.DTOs.Ngo;
using Food_Backend.Interfaces;
using Food_Backend.Models;

namespace Food_Backend.Services
{
    public class NGOProfileService : INGOProfileService
    {
        private readonly INGOProfileRepository _ngoProfileRepository;
        private readonly IUserRepository _userRepository;

        public NGOProfileService(INGOProfileRepository ngoProfileRepository, IUserRepository userRepository)
        {
            _ngoProfileRepository = ngoProfileRepository;
            _userRepository = userRepository;
        }

        public async Task CreateProfileAsync(CreateNgoProfileRequestDto request)
        {
            var ngoUser = await _userRepository.GetByIdAsync(request.NgoUserId)
                ?? throw new InvalidOperationException(
                    $"No user exists with Id {request.NgoUserId}. Register an NGO account via /api/auth/register (role NGO), then use that user's Id as NgoUserId, or call this API while logged in as that NGO with NgoUserId omitted or 0.");

            if (ngoUser.Role != UserRole.NGO)
            {
                throw new InvalidOperationException(
                    $"User Id {request.NgoUserId} exists but role is {ngoUser.Role}, not NGO. Use an NGO user's Id.");
            }

            var existing = await _ngoProfileRepository.GetByUserIdAsync(request.NgoUserId);
            if (existing != null)
            {
                throw new InvalidOperationException("NGO profile already exists for this user.");
            }

            var profile = new NGOProfile
            {
                UserId = request.NgoUserId,
                CapacityPerDayKg = request.CapacityPerDayKg,
                CurrentLoadKg = request.CurrentLoadKg,
                Latitude = request.Latitude,
                Longitude = request.Longitude,
                ServiceRadiusKm = request.ServiceRadiusKm
            };

            await _ngoProfileRepository.AddAsync(profile);
        }

        public async Task<List<NgoProfileResponseDto>> GetAllAsync()
        {
            var profiles = await _ngoProfileRepository.GetAllAsync();
            return profiles.Select(x => new NgoProfileResponseDto
            {
                NgoUserId = x.UserId,
                NgoName = x.User.FullName,
                CapacityPerDayKg = x.CapacityPerDayKg,
                CurrentLoadKg = x.CurrentLoadKg,
                Latitude = x.Latitude,
                Longitude = x.Longitude,
                ServiceRadiusKm = x.ServiceRadiusKm
            }).ToList();
        }
    }
}
