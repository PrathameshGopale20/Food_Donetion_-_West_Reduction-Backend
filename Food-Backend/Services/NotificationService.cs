using Food_Backend.DTOs.Notification;
using Food_Backend.Interfaces;
using Food_Backend.Models;

namespace Food_Backend.Services
{
    public class NotificationService : INotificationService
    {
        private readonly INotificationRepository _notifications;
        private readonly IFoodDonationRepository _donations;
        private readonly INGOProfileRepository _ngoProfiles;
        private readonly IUserRepository _users;

        public NotificationService(
            INotificationRepository notifications,
            IFoodDonationRepository donations,
            INGOProfileRepository ngoProfiles,
            IUserRepository users
        )
        {
            _notifications = notifications;
            _donations = donations;
            _ngoProfiles = ngoProfiles;
            _users = users;
        }

        public async Task<List<NotificationResponseDto>> GetForUserAsync(int userId)
        {
            var items = await _notifications.GetByUserIdAsync(userId);
            return items.Select(x => new NotificationResponseDto
            {
                Id = x.Id,
                Message = x.Message,
                IsRead = x.IsRead,
                CreatedAtUtc = x.CreatedAtUtc,
                Type = x.Type,
                RelatedEntityId = x.RelatedEntityId
            }).ToList();
        }

        public async Task CreateAsync(CreateNotificationRequestDto dto)
        {
            await _notifications.AddAsync(new Notification
            {
                UserId = dto.UserId,
                Message = dto.Message,
                IsRead = false,
                CreatedAtUtc = DateTime.UtcNow,
                Type = dto.Type,
                RelatedEntityId = dto.RelatedEntityId
            });
        }

        public async Task MarkAllReadAsync(int userId)
        {
            await _notifications.MarkAllReadAsync(userId);
        }

        public async Task NotifyNearbyNgosForNewDonationAsync(int donationId)
        {
            var donation = await _donations.GetByIdAsync(donationId);
            if (donation == null)
            {
                return;
            }

            var nearby = await _ngoProfiles.GetNearbyAsync(donation.Latitude, donation.Longitude, 25);
            if (nearby.Count == 0)
            {
                nearby = await _ngoProfiles.GetAllAsync();
            }

            var toCreate = new List<Notification>();
            foreach (var profile in nearby.DistinctBy(x => x.UserId))
            {
                if (await _notifications.ExistsUnreadAsync(profile.UserId, "NewDonationNearby", donation.Id))
                {
                    continue;
                }

                toCreate.Add(new Notification
                {
                    UserId = profile.UserId,
                    Message = $"New food posted nearby: {donation.FoodName} ({donation.QuantityKg} kg). Donation #{donation.Id}.",
                    IsRead = false,
                    CreatedAtUtc = DateTime.UtcNow,
                    Type = "NewDonationNearby",
                    RelatedEntityId = donation.Id
                });
            }

            if (toCreate.Count > 0)
            {
                await _notifications.AddRangeAsync(toCreate);
            }
        }

        public async Task NotifyVolunteersOnAcceptAsync(int donationId, int ngoUserId)
        {
            var donation = await _donations.GetByIdAsync(donationId);
            if (donation == null)
            {
                return;
            }

            var ngo = await _users.GetByIdAsync(ngoUserId);
            var volunteers = await _users.GetByRoleAsync(UserRole.Volunteer);

            var toCreate = new List<Notification>();
            foreach (var v in volunteers)
            {
                if (await _notifications.ExistsUnreadAsync(v.Id, "NgoAcceptedDonation", donation.Id))
                {
                    continue;
                }

                toCreate.Add(new Notification
                {
                    UserId = v.Id,
                    Message =
                        $"NGO accepted food: {donation.FoodName} (#{donation.Id}). Accepted by {ngo?.FullName ?? "NGO"}.",
                    IsRead = false,
                    CreatedAtUtc = DateTime.UtcNow,
                    Type = "NgoAcceptedDonation",
                    RelatedEntityId = donation.Id
                });
            }

            if (toCreate.Count > 0)
            {
                await _notifications.AddRangeAsync(toCreate);
            }
        }

        public async Task NotifyDonorAndNgoOnDeliveryAsync(int donationId)
        {
            var donation = await _donations.GetByIdAsync(donationId);
            if (donation == null)
            {
                return;
            }

            var toCreate = new List<Notification>();

            if (!await _notifications.ExistsUnreadAsync(donation.DonorId, "DeliveryCompleted", donation.Id))
            {
                toCreate.Add(new Notification
                {
                    UserId = donation.DonorId,
                    Message = $"Delivery completed for your donation: {donation.FoodName} (#{donation.Id}).",
                    IsRead = false,
                    CreatedAtUtc = DateTime.UtcNow,
                    Type = "DeliveryCompleted",
                    RelatedEntityId = donation.Id
                });
            }

            if (donation.AcceptedNgoId.HasValue
                && !await _notifications.ExistsUnreadAsync(donation.AcceptedNgoId.Value, "DeliveryCompletedNgo", donation.Id))
            {
                toCreate.Add(new Notification
                {
                    UserId = donation.AcceptedNgoId.Value,
                    Message = $"Delivery completed for accepted food: {donation.FoodName} (#{donation.Id}).",
                    IsRead = false,
                    CreatedAtUtc = DateTime.UtcNow,
                    Type = "DeliveryCompletedNgo",
                    RelatedEntityId = donation.Id
                });
            }

            if (toCreate.Count > 0)
            {
                await _notifications.AddRangeAsync(toCreate);
            }
        }

        public async Task SendExpiryAlertsAsync()
        {
            var now = DateTime.UtcNow;
            var soon = now.AddHours(1);

            var posted = await _donations.GetAvailableAsync();
            var expiringSoon = posted.Where(x => x.ExpiresAtUtc > now && x.ExpiresAtUtc <= soon).ToList();
            if (expiringSoon.Count == 0)
            {
                return;
            }

            foreach (var donation in expiringSoon)
            {
                var nearby = await _ngoProfiles.GetNearbyAsync(donation.Latitude, donation.Longitude, 25);
                if (nearby.Count == 0)
                {
                    nearby = await _ngoProfiles.GetAllAsync();
                }

                var toCreate = new List<Notification>();
                foreach (var profile in nearby.DistinctBy(x => x.UserId))
                {
                    if (await _notifications.ExistsUnreadAsync(profile.UserId, "ExpiryAlert", donation.Id))
                    {
                        continue;
                    }

                    toCreate.Add(new Notification
                    {
                        UserId = profile.UserId,
                        Message =
                            $"Expiry alert: {donation.FoodName} (#{donation.Id}) expires at {donation.ExpiresAtUtc:O}.",
                        IsRead = false,
                        CreatedAtUtc = DateTime.UtcNow,
                        Type = "ExpiryAlert",
                        RelatedEntityId = donation.Id
                    });
                }

                if (toCreate.Count > 0)
                {
                    await _notifications.AddRangeAsync(toCreate);
                }
            }
        }
    }
}
