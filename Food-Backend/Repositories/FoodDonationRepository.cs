using Food_Backend.Data;
using Food_Backend.Interfaces;
using Food_Backend.Models;
using Microsoft.EntityFrameworkCore;

namespace Food_Backend.Repositories
{
    public class FoodDonationRepository : IFoodDonationRepository
    {
        private readonly ApplicationDbContext _context;

        public FoodDonationRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task AddAsync(FoodDonation donation)
        {
            _context.FoodDonations.Add(donation);
            await _context.SaveChangesAsync();
        }

        public async Task<FoodDonation?> GetByIdAsync(int id)
        {
            return await _context.FoodDonations
                .Include(x => x.VolunteerAssignment)
                .FirstOrDefaultAsync(x => x.Id == id);
        }

        public async Task<List<FoodDonation>> GetAvailableAsync()
        {
            return await _context.FoodDonations
                .Where(x => x.Status == DonationStatus.Posted)
                .OrderByDescending(x => x.UrgencyLevel)
                .ThenBy(x => x.ExpiresAtUtc)
                .ToListAsync();
        }

        public async Task<List<FoodDonation>> GetActiveFoodBoardAsync()
        {
            return await _context.FoodDonations
                .AsNoTracking()
                .Include(x => x.Donor)
                .Include(x => x.AcceptedNgo)
                .Where(x => x.Status != DonationStatus.Delivered)
                .OrderByDescending(x => x.UrgencyLevel)
                .ThenBy(x => x.ExpiresAtUtc)
                .ToListAsync();
        }

        public async Task<List<FoodDonation>> GetByDonorIdAsync(int donorUserId)
        {
            return await _context.FoodDonations
                .AsNoTracking()
                .Include(x => x.AcceptedNgo)
                .Where(x => x.DonorId == donorUserId)
                .OrderByDescending(x => x.CreatedAtUtc)
                .ToListAsync();
        }

        public async Task<List<FoodDonation>> GetAcceptedByNgoAsync(int ngoId)
        {
            return await _context.FoodDonations
                .Where(x =>
                    x.AcceptedNgoId == ngoId
                    && (x.Status == DonationStatus.Accepted
                        || x.Status == DonationStatus.Assigned
                        || x.Status == DonationStatus.Picked))
                .OrderByDescending(x => x.CreatedAtUtc)
                .ToListAsync();
        }

        public async Task<List<FoodDonation>> GetByVolunteerIdAsync(int volunteerUserId)
        {
            return await _context.FoodDonations
                .Include(x => x.VolunteerAssignment)
                .Where(x => x.VolunteerAssignment != null && x.VolunteerAssignment.VolunteerId == volunteerUserId)
                .Where(x => x.Status == DonationStatus.Assigned || x.Status == DonationStatus.Picked)
                .OrderByDescending(x => x.CreatedAtUtc)
                .ToListAsync();
        }

        public async Task<List<FoodDonation>> GetDashboardDonationsAsync(DateTime? fromUtc, DateTime? toUtc, DonationStatus? status, string? location)
        {
            var query = _context.FoodDonations
                .AsNoTracking()
                .Include(x => x.Donor)
                .Include(x => x.AcceptedNgo)
                .Include(x => x.VolunteerAssignment)
                    .ThenInclude(x => x!.Volunteer)
                .AsQueryable();

            if (fromUtc.HasValue)
            {
                query = query.Where(x => x.CreatedAtUtc >= fromUtc.Value);
            }

            if (toUtc.HasValue)
            {
                query = query.Where(x => x.CreatedAtUtc <= toUtc.Value);
            }

            if (status.HasValue)
            {
                query = query.Where(x => x.Status == status.Value);
            }

            if (!string.IsNullOrWhiteSpace(location))
            {
                query = query.Where(x => EF.Functions.ILike(x.LocationAddress, $"%{location}%"));
            }

            return await query
                .OrderByDescending(x => x.CreatedAtUtc)
                .ToListAsync();
        }

        public async Task<List<FoodDonation>> GetUrgentFoodAsync(DateTime? fromUtc, DateTime? toUtc, string? location)
        {
            var query = _context.FoodDonations
                .AsNoTracking()
                .Include(x => x.Donor)
                .Where(x => x.UrgencyLevel == UrgencyLevel.High)
                .AsQueryable();

            if (fromUtc.HasValue)
            {
                query = query.Where(x => x.CreatedAtUtc >= fromUtc.Value);
            }

            if (toUtc.HasValue)
            {
                query = query.Where(x => x.CreatedAtUtc <= toUtc.Value);
            }

            if (!string.IsNullOrWhiteSpace(location))
            {
                query = query.Where(x => EF.Functions.ILike(x.LocationAddress, $"%{location}%"));
            }

            return await query
                .OrderBy(x => x.ExpiresAtUtc)
                .ToListAsync();
        }

        public async Task<Dictionary<DateTime, int>> GetDailyDonationsAsync(DateTime fromUtc, DateTime toUtc)
        {
            return await _context.FoodDonations
                .AsNoTracking()
                .Where(x => x.CreatedAtUtc >= fromUtc && x.CreatedAtUtc <= toUtc)
                .GroupBy(x => x.CreatedAtUtc.Date)
                .Select(g => new { Day = g.Key, Count = g.Count() })
                .ToDictionaryAsync(x => x.Day, x => x.Count);
        }

        public async Task<Dictionary<DateTime, int>> GetDailyDeliveriesAsync(DateTime fromUtc, DateTime toUtc)
        {
            return await _context.FoodDonations
                .AsNoTracking()
                .Where(x => x.Status == DonationStatus.Delivered)
                .Where(x => x.VolunteerAssignment != null && x.VolunteerAssignment.DeliveredAtUtc.HasValue)
                .Where(x => x.VolunteerAssignment!.DeliveredAtUtc!.Value >= fromUtc && x.VolunteerAssignment.DeliveredAtUtc.Value <= toUtc)
                .GroupBy(x => x.VolunteerAssignment!.DeliveredAtUtc!.Value.Date)
                .Select(g => new { Day = g.Key, Count = g.Count() })
                .ToDictionaryAsync(x => x.Day, x => x.Count);
        }

        public async Task<VolunteerAssignment?> GetAssignmentByFoodDonationIdAsync(int donationId)
        {
            return await _context.VolunteerAssignments.FirstOrDefaultAsync(x => x.FoodDonationId == donationId);
        }

        public async Task<int> CountDonationsAsync()
        {
            return await _context.FoodDonations.AsNoTracking().CountAsync();
        }

        public async Task<int> CountDeliveriesAsync()
        {
            return await _context.FoodDonations.AsNoTracking().CountAsync(x => x.Status == DonationStatus.Delivered);
        }

        public async Task SaveChangesAsync()
        {
            await _context.SaveChangesAsync();
        }
    }
}
