using Food_Backend.DTOs.Donation;
using Food_Backend.DTOs.Ngo;
using Food_Backend.DTOs.Volunteer;
using Food_Backend.Interfaces;
using Food_Backend.Models;
using Microsoft.Extensions.Logging;

namespace Food_Backend.Services
{
    public class FoodDonationService : IFoodDonationService
    {
        private readonly IFoodDonationRepository _foodDonationRepository;
        private readonly IExpiryPredictionService _expiryPredictionService;
        private readonly INGOProfileRepository _ngoProfileRepository;
        private readonly INgoRecommendationService _ngoRecommendationService;
        private readonly IUserRepository _userRepository;
        private readonly IVolunteerAssignmentRepository _volunteerAssignmentRepository;
        private readonly IImpactMetricRepository _impactMetricRepository;
        private readonly INotificationService _notificationService;
        private readonly ILogger<FoodDonationService> _logger;

        public FoodDonationService(
            IFoodDonationRepository foodDonationRepository,
            IExpiryPredictionService expiryPredictionService,
            INGOProfileRepository ngoProfileRepository,
            INgoRecommendationService ngoRecommendationService,
            IUserRepository userRepository,
            IVolunteerAssignmentRepository volunteerAssignmentRepository,
            IImpactMetricRepository impactMetricRepository,
            INotificationService notificationService,
            ILogger<FoodDonationService> logger)
        {
            _foodDonationRepository = foodDonationRepository;
            _expiryPredictionService = expiryPredictionService;
            _ngoProfileRepository = ngoProfileRepository;
            _ngoRecommendationService = ngoRecommendationService;
            _userRepository = userRepository;
            _volunteerAssignmentRepository = volunteerAssignmentRepository;
            _impactMetricRepository = impactMetricRepository;
            _notificationService = notificationService;
            _logger = logger;
        }

        public async Task<FoodDonationResponseDto> AddFoodAsync(AddFoodDonationRequestDto request, int donorUserId)
        {
            var donor = await _userRepository.GetByIdAsync(donorUserId) ?? throw new Exception("Donor user not found.");
            if (donor.Role != UserRole.Donor)
            {
                throw new Exception("Only donor can post food.");
            }

            var prediction = _expiryPredictionService.Predict(request.FoodType, request.CurrentTemperatureCelsius);
            var donation = new FoodDonation
            {
                FoodName = request.FoodName,
                QuantityKg = request.QuantityKg,
                FoodType = request.FoodType,
                LocationAddress = request.LocationAddress,
                Latitude = request.Latitude,
                Longitude = request.Longitude,
                CurrentTemperatureCelsius = request.CurrentTemperatureCelsius,
                DonorId = donorUserId,
                Status = DonationStatus.Posted,
                ExpiresAtUtc = prediction.expiresAtUtc,
                UrgencyLevel = prediction.urgencyLevel
            };

            await _foodDonationRepository.AddAsync(donation);
            await _notificationService.NotifyNearbyNgosForNewDonationAsync(donation.Id);
            return MapDonationResponse(donation);
        }

        public async Task<List<FoodDonationResponseDto>> GetAvailableFoodAsync()
        {
            var donations = await _foodDonationRepository.GetAvailableAsync();
            return donations.Select(MapDonationResponse).ToList();
        }

        public async Task<List<FoodDonationResponseDto>> GetDonationsByDonorAsync(int donorUserId)
        {
            var donor = await _userRepository.GetByIdAsync(donorUserId) ?? throw new Exception("Donor user not found.");
            if (donor.Role != UserRole.Donor)
            {
                throw new Exception("Only donor can list their donations.");
            }

            var donations = await _foodDonationRepository.GetByDonorIdAsync(donorUserId);
            return donations.Select(MapDonationResponse).ToList();
        }

        public async Task<List<FoodDonationResponseDto>> GetAcceptedFoodByNgoAsync(int ngoId)
        {
            var donations = await _foodDonationRepository.GetAcceptedByNgoAsync(ngoId);
            return donations.Select(MapDonationResponse).ToList();
        }

        public async Task<NgoRecommendationResponseDto> GetRecommendedNgoAsync(int donationId)
        {
            var donation = await _foodDonationRepository.GetByIdAsync(donationId) ?? throw new Exception("Food donation not found.");
            if (donation.Status != DonationStatus.Posted)
            {
                throw new Exception("Recommendation allowed only for Posted food.");
            }

            var candidateNgos = await _ngoProfileRepository.GetNearbyAsync(donation.Latitude, donation.Longitude, 25);
            if (candidateNgos.Count == 0)
            {
                // Fallback to all NGOs so we still return the best available option.
                candidateNgos = await _ngoProfileRepository.GetAllAsync();
            }

            if (candidateNgos.Count == 0)
            {
                throw new InvalidOperationException("No NGO profile is available in the system.");
            }

            return _ngoRecommendationService.Recommend(donation, candidateNgos);
        }

        public async Task AcceptFoodAsync(int donationId, int ngoUserId)
        {
            var donation = await _foodDonationRepository.GetByIdAsync(donationId) ?? throw new Exception("Food donation not found.");
            if (donation.Status != DonationStatus.Posted)
            {
                throw new Exception("Only Posted food can be accepted.");
            }

            var ngo = await _userRepository.GetByIdAsync(ngoUserId) ?? throw new Exception("NGO user not found.");
            if (ngo.Role != UserRole.NGO)
            {
                throw new Exception("Only NGO can accept food.");
            }

            var ngoProfile = await _ngoProfileRepository.GetByUserIdAsync(ngoUserId)
                ?? throw new InvalidOperationException("NGO profile not found. Please complete NGO profile setup first.");
            var remainingCapacity = ngoProfile.CapacityPerDayKg - ngoProfile.CurrentLoadKg;
            if (remainingCapacity < donation.QuantityKg)
            {
                throw new InvalidOperationException(
                    $"NGO has insufficient capacity to accept this food. Remaining: {remainingCapacity} kg, required: {donation.QuantityKg} kg."
                );
            }

            donation.Status = DonationStatus.Accepted;
            donation.AcceptedByNgoId = ngoUserId;
            donation.AcceptedAtUtc = DateTime.UtcNow;
            ngoProfile.CurrentLoadKg += donation.QuantityKg;

            await _ngoProfileRepository.SaveChangesAsync();
            await _foodDonationRepository.SaveChangesAsync();
            await _notificationService.NotifyVolunteersOnAcceptAsync(donationId, ngoUserId);
            // If no users have Role=Volunteer, auto-assign is skipped and status stays Accepted.
            // NGO can assign later via AssignVolunteerAsync with Mode=Manual (donation must still be Accepted).
            await TryAutoAssignVolunteerAfterAcceptAsync(donation, ngoUserId);
        }

        /// <summary>
        /// Assigns a volunteer while donation is <see cref="DonationStatus.Accepted"/>.
        /// Use <c>Mode=Manual</c> and <c>VolunteerUserId</c> when auto-assign was skipped (e.g. no volunteers in system).
        /// </summary>
        public async Task AssignVolunteerAsync(int donationId, AssignVolunteerRequestDto request)
        {
            var donation = await _foodDonationRepository.GetByIdAsync(donationId) ?? throw new Exception("Food donation not found.");
            if (donation.Status != DonationStatus.Accepted)
            {
                throw new Exception("Volunteer can be assigned only when donation is Accepted.");
            }

            var existing = await _volunteerAssignmentRepository.GetByDonationIdAsync(donationId);
            if (existing != null)
            {
                throw new Exception("Volunteer already assigned.");
            }

            int volunteerUserId;
            if (request.Mode.Equals("Manual", StringComparison.OrdinalIgnoreCase))
            {
                if (!request.VolunteerUserId.HasValue)
                {
                    throw new Exception("VolunteerUserId is required in manual mode.");
                }

                volunteerUserId = request.VolunteerUserId.Value;
                var volunteer = await _userRepository.GetByIdAsync(volunteerUserId) ?? throw new Exception("Volunteer user not found.");
                if (volunteer.Role != UserRole.Volunteer)
                {
                    throw new Exception("Selected user is not a Volunteer.");
                }
            }
            else
            {
                var picked = await SelectAutoVolunteerUserIdAsync(donation);
                if (!picked.HasValue)
                {
                    throw new Exception("No volunteer is available for auto assignment.");
                }

                volunteerUserId = picked.Value;
            }

            await PersistVolunteerAssignmentAsync(donation, volunteerUserId, request.AssignedByUserId, request.Mode);
        }

        public async Task UpdateDeliveryStatusAsync(int donationId, UpdateDeliveryStatusRequestDto request)
        {
            var donation = await _foodDonationRepository.GetByIdAsync(donationId)
                ?? throw new InvalidOperationException("Food donation not found.");
            var assignment = await _volunteerAssignmentRepository.GetByDonationIdAsync(donationId)
                ?? throw new InvalidOperationException("Volunteer assignment not found. Please assign volunteer first.");
            if (request.VolunteerUserId.HasValue && assignment.VolunteerId != request.VolunteerUserId.Value)
            {
                throw new InvalidOperationException("Only assigned volunteer can update delivery status.");
            }

            if (request.Status.Equals("Picked", StringComparison.OrdinalIgnoreCase))
            {
                if (donation.Status != DonationStatus.Assigned)
                {
                    throw new InvalidOperationException("Status can move to Picked only from Assigned.");
                }

                donation.Status = DonationStatus.Picked;
                assignment.Status = "Picked";
                assignment.PickedAtUtc = DateTime.UtcNow;
                await _volunteerAssignmentRepository.SaveChangesAsync();
                await _foodDonationRepository.SaveChangesAsync();
                return;
            }

            if (request.Status.Equals("Delivered", StringComparison.OrdinalIgnoreCase))
            {
                if (donation.Status != DonationStatus.Picked)
                {
                    throw new InvalidOperationException("Status can move to Delivered only from Picked.");
                }

                donation.Status = DonationStatus.Delivered;
                assignment.Status = "Delivered";
                assignment.DeliveredAtUtc = DateTime.UtcNow;

                // Release NGO load once delivery is completed.
                if (donation.AcceptedNgoId.HasValue)
                {
                    var ngoProfile = await _ngoProfileRepository.GetByUserIdAsync(donation.AcceptedNgoId.Value);
                    if (ngoProfile != null)
                    {
                        ngoProfile.CurrentLoadKg = Math.Max(0, ngoProfile.CurrentLoadKg - donation.QuantityKg);
                        await _ngoProfileRepository.SaveChangesAsync();
                    }
                }

                var impact = new ImpactMetric
                {
                    FoodDonationId = donation.Id,
                    FoodSavedKg = donation.QuantityKg,
                    PeopleServedApprox = (int)Math.Ceiling(donation.QuantityKg * 2),
                    DeliveryCompletedAtUtc = DateTime.UtcNow
                };
                await _impactMetricRepository.AddAsync(impact);
                await _volunteerAssignmentRepository.SaveChangesAsync();
                await _foodDonationRepository.SaveChangesAsync();
                await _notificationService.NotifyDonorAndNgoOnDeliveryAsync(donationId);
                return;
            }

            throw new InvalidOperationException("Invalid status. Allowed values are Picked and Delivered.");
        }

        public async Task<List<VolunteerTaskResponseDto>> GetVolunteerTasksAsync(int volunteerUserId)
        {
            var volunteer = await _userRepository.GetByIdAsync(volunteerUserId) ?? throw new Exception("Volunteer user not found.");
            if (volunteer.Role != UserRole.Volunteer)
            {
                throw new Exception("Only volunteer can view volunteer tasks.");
            }

            var assignments = await _volunteerAssignmentRepository.GetByVolunteerIdAsync(volunteerUserId);
            var active = assignments.Where(a =>
                string.Equals(a.Status, "Assigned", StringComparison.OrdinalIgnoreCase)
                || string.Equals(a.Status, "Picked", StringComparison.OrdinalIgnoreCase));

            return active.Select(a =>
            {
                var donation = a.FoodDonation;
                return new VolunteerTaskResponseDto
                {
                    AssignmentId = a.Id,
                    FoodDonationId = donation.Id,
                    FoodName = donation.FoodName,
                    QuantityKg = donation.QuantityKg,
                    FoodType = donation.FoodType,
                    LocationAddress = donation.LocationAddress,
                    Status = a.Status,
                    ExpiresAtUtc = donation.ExpiresAtUtc,
                    UrgencyLevel = donation.UrgencyLevel.ToString(),
                    Latitude = donation.Latitude,
                    Longitude = donation.Longitude,
                    AcceptedNgoId = donation.AcceptedNgoId,
                    AcceptedNgoName = donation.AcceptedNgo?.FullName,
                    NgoLatitude = donation.AcceptedNgo?.Latitude,
                    NgoLongitude = donation.AcceptedNgo?.Longitude
                };
            }).ToList();
        }

        public async Task<List<FoodDonationResponseDto>> GetVolunteerActiveFoodBoardAsync(int volunteerUserId)
        {
            var volunteer = await _userRepository.GetByIdAsync(volunteerUserId) ?? throw new Exception("Volunteer user not found.");
            if (volunteer.Role != UserRole.Volunteer)
            {
                throw new Exception("Only volunteer can view the active food board.");
            }

            var donations = await _foodDonationRepository.GetActiveFoodBoardAsync();
            return donations.Select(MapDonationResponse).ToList();
        }

        /// <summary>
        /// After NGO accept: auto-picks a volunteer when any exist; otherwise leaves donation <see cref="DonationStatus.Accepted"/>.
        /// </summary>
        private async Task TryAutoAssignVolunteerAfterAcceptAsync(FoodDonation donation, int ngoUserId)
        {
            var existing = await _volunteerAssignmentRepository.GetByDonationIdAsync(donation.Id);
            if (existing != null)
            {
                _logger.LogWarning(
                    "Skip auto-assign: donation {DonationId} already has assignment {AssignmentId}",
                    donation.Id,
                    existing.Id);
                return;
            }

            if (donation.Status != DonationStatus.Accepted)
            {
                return;
            }

            var volunteerUserId = await SelectAutoVolunteerUserIdAsync(donation);
            if (!volunteerUserId.HasValue)
            {
                _logger.LogWarning(
                    "No volunteer available after NGO accept; donation {DonationId} remains Accepted",
                    donation.Id);
                return;
            }

            _logger.LogInformation(
                "Auto-assign after NGO accept: donationId={DonationId}, volunteerUserId={VolunteerUserId}, ngoUserId={NgoUserId}",
                donation.Id,
                volunteerUserId.Value,
                ngoUserId);

            await PersistVolunteerAssignmentAsync(donation, volunteerUserId.Value, ngoUserId, "Auto");
        }

        private async Task<int?> SelectAutoVolunteerUserIdAsync(FoodDonation donation)
        {
            var volunteers = await _userRepository.GetByRoleAsync(UserRole.Volunteer);
            if (volunteers.Count == 0)
            {
                return null;
            }

            static bool HasNonZeroCoords(decimal lat, decimal lon) =>
                Math.Abs(lat) > 0.000001m || Math.Abs(lon) > 0.000001m;

            if (HasNonZeroCoords(donation.Latitude, donation.Longitude))
            {
                var withVolunteerCoords = volunteers
                    .Where(v => HasNonZeroCoords(v.Latitude, v.Longitude))
                    .ToList();
                if (withVolunteerCoords.Count > 0)
                {
                    return withVolunteerCoords
                        .OrderBy(v => HaversineKm(donation.Latitude, donation.Longitude, v.Latitude, v.Longitude))
                        .ThenBy(v => v.Id)
                        .First()
                        .Id;
                }
            }

            var ranked = new List<(int volunteerId, int activeCount)>();
            foreach (var volunteer in volunteers)
            {
                var activeCount = await _volunteerAssignmentRepository.GetActiveAssignmentsCountForVolunteerAsync(volunteer.Id);
                ranked.Add((volunteer.Id, activeCount));
            }

            return ranked.OrderBy(x => x.activeCount).ThenBy(x => x.volunteerId).First().volunteerId;
        }

        private async Task PersistVolunteerAssignmentAsync(
            FoodDonation donation,
            int volunteerUserId,
            int? assignedByUserId,
            string assignmentMode)
        {
            var assignment = new VolunteerAssignment
            {
                FoodDonationId = donation.Id,
                VolunteerId = volunteerUserId,
                AssignedByUserId = assignedByUserId,
                AssignmentMode = assignmentMode,
                Status = "Assigned",
                AssignedAtUtc = DateTime.UtcNow
            };

            await _volunteerAssignmentRepository.AddAsync(assignment);
            donation.AssignedVolunteerId = volunteerUserId;
            donation.Status = DonationStatus.Assigned;
            await _foodDonationRepository.SaveChangesAsync();

            _logger.LogInformation(
                "Volunteer assignment saved: donationId={DonationId}, volunteerUserId={VolunteerUserId}, mode={Mode}, status={Status}",
                donation.Id,
                volunteerUserId,
                assignmentMode,
                donation.Status);
        }

        private static double HaversineKm(decimal lat1, decimal lon1, decimal lat2, decimal lon2)
        {
            const double earthKm = 6371.0;
            static double Rad(decimal deg) => (double)deg * Math.PI / 180.0;

            var dLat = Rad(lat2 - lat1);
            var dLon = Rad(lon2 - lon1);
            var a = Math.Sin(dLat / 2) * Math.Sin(dLat / 2)
                    + Math.Cos(Rad(lat1)) * Math.Cos(Rad(lat2)) * Math.Sin(dLon / 2) * Math.Sin(dLon / 2);
            var c = 2 * Math.Atan2(Math.Sqrt(a), Math.Sqrt(1 - a));
            return earthKm * c;
        }

        private static FoodDonationResponseDto MapDonationResponse(FoodDonation donation)
        {
            return new FoodDonationResponseDto
            {
                Id = donation.Id,
                FoodName = donation.FoodName,
                QuantityKg = donation.QuantityKg,
                FoodType = donation.FoodType,
                LocationAddress = donation.LocationAddress,
                Latitude = donation.Latitude,
                Longitude = donation.Longitude,
                Status = donation.Status.ToString(),
                ExpiresAtUtc = donation.ExpiresAtUtc,
                UrgencyLevel = donation.UrgencyLevel.ToString(),
                AcceptedByNgoId = donation.AcceptedByNgoId,
                AcceptedAtUtc = donation.AcceptedAtUtc,
                CreatedAtUtc = donation.CreatedAtUtc,
                AcceptedNgoName = donation.AcceptedNgo?.FullName,
                DonorName = donation.Donor?.FullName,
                AssignedVolunteerId = donation.AssignedVolunteerId
            };
        }
    }
}
