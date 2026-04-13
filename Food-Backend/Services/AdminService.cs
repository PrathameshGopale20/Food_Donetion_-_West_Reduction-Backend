using Food_Backend.DTOs.Admin;
using Food_Backend.Interfaces;
using Food_Backend.Models;

namespace Food_Backend.Services
{
    public class AdminService : IAdminService
    {
        private readonly IFoodDonationRepository _foodDonationRepository;
        private readonly IUserRepository _userRepository;

        public AdminService(IFoodDonationRepository foodDonationRepository, IUserRepository userRepository)
        {
            _foodDonationRepository = foodDonationRepository;
            _userRepository = userRepository;
        }

        public async Task<AdminDashboardResponseDto> GetDashboardAsync(AdminDashboardQueryDto query)
        {
            var normalizedFromUtc = NormalizeToUtc(query.FromDateUtc);
            var normalizedToUtc = NormalizeToUtc(query.ToDateUtc);
            var parsedStatus = ParseStatus(query.Status);
            var donations = await _foodDonationRepository.GetDashboardDonationsAsync(
                normalizedFromUtc,
                normalizedToUtc,
                parsedStatus,
                query.Location
            );

            var activeNgos = await _userRepository.GetByRoleAsync(UserRole.NGO);
            var activeVolunteers = await _userRepository.GetByRoleAsync(UserRole.Volunteer);
            var totalDonations = await _foodDonationRepository.CountDonationsAsync();
            var totalDeliveries = await _foodDonationRepository.CountDeliveriesAsync();

            var rows = donations.Select(d => new AdminDashboardRowDto
            {
                DonationId = d.Id,
                FoodName = d.FoodName,
                QuantityKg = d.QuantityKg,
                DonorName = d.Donor.FullName,
                NgoName = d.AcceptedNgo?.FullName,
                VolunteerName = d.VolunteerAssignment?.Volunteer?.FullName,
                PickupLocation = d.LocationAddress,
                DeliveryLocation = d.AcceptedNgo != null ? $"NGO: {d.AcceptedNgo.FullName}" : null,
                Status = d.Status.ToString(),
                CreatedAtUtc = d.CreatedAtUtc,
                DeliveredAtUtc = d.VolunteerAssignment?.DeliveredAtUtc,
                PickupLatitude = d.Latitude,
                PickupLongitude = d.Longitude,
                NgoLatitude = d.AcceptedNgo?.Latitude,
                NgoLongitude = d.AcceptedNgo?.Longitude,
                UrgencyLevel = d.UrgencyLevel.ToString(),
                DonorToNgoKm = TryComputeDonorToNgoKm(d)
            }).ToList();

            return new AdminDashboardResponseDto
            {
                Summary = new AdminDashboardSummaryDto
                {
                    TotalDonations = totalDonations,
                    TotalDeliveries = totalDeliveries,
                    ActiveNgosCount = activeNgos.Count,
                    ActiveVolunteersCount = activeVolunteers.Count
                },
                Rows = rows
            };
        }

        public async Task<AdminAnalyticsResponseDto> GetAnalyticsAsync(AdminDashboardQueryDto query)
        {
            var normalizedFromUtc = NormalizeToUtc(query.FromDateUtc);
            var normalizedToUtc = NormalizeToUtc(query.ToDateUtc);

            var fromUtc = normalizedFromUtc?.Date ?? DateTime.UtcNow.Date.AddDays(-6);
            var toUtc = normalizedToUtc?.Date.AddDays(1).AddTicks(-1) ?? DateTime.UtcNow.Date.AddDays(1).AddTicks(-1);

            var dailyDonations = await _foodDonationRepository.GetDailyDonationsAsync(fromUtc, toUtc);
            var dailyDeliveries = await _foodDonationRepository.GetDailyDeliveriesAsync(fromUtc, toUtc);

            var days = Enumerable.Range(0, (toUtc.Date - fromUtc.Date).Days + 1)
                .Select(offset => fromUtc.Date.AddDays(offset))
                .ToList();

            var dailyStats = days.Select(day => new DailyAdminAnalyticsDto
            {
                DateUtc = day,
                DonationsCount = dailyDonations.TryGetValue(day, out var donationCount) ? donationCount : 0,
                DeliveriesCount = dailyDeliveries.TryGetValue(day, out var deliveryCount) ? deliveryCount : 0
            }).ToList();

            var allInScope = await _foodDonationRepository.GetDashboardDonationsAsync(
                normalizedFromUtc,
                normalizedToUtc,
                null,
                query.Location
            );

            return new AdminAnalyticsResponseDto
            {
                DailyStats = dailyStats,
                PostedCount = allInScope.Count(x => x.Status == DonationStatus.Posted),
                AcceptedCount = allInScope.Count(x => x.Status == DonationStatus.Accepted),
                AssignedCount = allInScope.Count(x => x.Status == DonationStatus.Assigned),
                PickedCount = allInScope.Count(x => x.Status == DonationStatus.Picked),
                DeliveredCount = allInScope.Count(x => x.Status == DonationStatus.Delivered)
            };
        }

        public async Task<List<UrgentFoodResponseDto>> GetUrgentFoodAsync(AdminDashboardQueryDto query)
        {
            var normalizedFromUtc = NormalizeToUtc(query.FromDateUtc);
            var normalizedToUtc = NormalizeToUtc(query.ToDateUtc);
            var urgent = await _foodDonationRepository.GetUrgentFoodAsync(normalizedFromUtc, normalizedToUtc, query.Location);
            return urgent.Select(x => new UrgentFoodResponseDto
            {
                DonationId = x.Id,
                FoodName = x.FoodName,
                QuantityKg = x.QuantityKg,
                Location = x.LocationAddress,
                DonorName = x.Donor.FullName,
                UrgencyLevel = x.UrgencyLevel.ToString(),
                ExpiresAtUtc = x.ExpiresAtUtc,
                Status = x.Status.ToString()
            }).ToList();
        }

        private static DonationStatus? ParseStatus(string? status)
        {
            if (string.IsNullOrWhiteSpace(status))
            {
                return null;
            }

            return Enum.TryParse<DonationStatus>(status, true, out var parsedStatus) ? parsedStatus : null;
        }

        private static DateTime? NormalizeToUtc(DateTime? value)
        {
            if (!value.HasValue)
            {
                return null;
            }

            var dt = value.Value;
            if (dt.Kind == DateTimeKind.Utc)
            {
                return dt;
            }

            if (dt.Kind == DateTimeKind.Local)
            {
                return dt.ToUniversalTime();
            }

            // Query-string dates are often received as Unspecified kind.
            return DateTime.SpecifyKind(dt, DateTimeKind.Utc);
        }

        private static double? TryComputeDonorToNgoKm(FoodDonation d)
        {
            if (d.AcceptedNgo == null)
            {
                return null;
            }

            // Prefer donor profile coordinates; fall back to donation pickup coordinates.
            var donorLat = d.Donor.Latitude != 0 ? d.Donor.Latitude : d.Latitude;
            var donorLon = d.Donor.Longitude != 0 ? d.Donor.Longitude : d.Longitude;

            var ngoLat = d.AcceptedNgo.Latitude;
            var ngoLon = d.AcceptedNgo.Longitude;

            return HaversineKm(donorLat, donorLon, ngoLat, ngoLon);
        }

        private static double HaversineKm(decimal lat1, decimal lon1, decimal lat2, decimal lon2)
        {
            double ToRad(double deg) => deg * Math.PI / 180.0;

            var rlat1 = ToRad((double)lat1);
            var rlat2 = ToRad((double)lat2);
            var dLat = ToRad((double)(lat2 - lat1));
            var dLon = ToRad((double)(lon2 - lon1));

            var a = Math.Pow(Math.Sin(dLat / 2), 2)
                + Math.Cos(rlat1) * Math.Cos(rlat2) * Math.Pow(Math.Sin(dLon / 2), 2);
            var c = 2 * Math.Atan2(Math.Sqrt(a), Math.Sqrt(1 - a));
            return 6371 * c;
        }
    }
}
