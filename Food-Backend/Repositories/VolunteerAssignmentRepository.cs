using Food_Backend.Data;
using Food_Backend.Interfaces;
using Food_Backend.Models;
using Microsoft.EntityFrameworkCore;

namespace Food_Backend.Repositories
{
    public class VolunteerAssignmentRepository : IVolunteerAssignmentRepository
    {
        private readonly ApplicationDbContext _context;

        public VolunteerAssignmentRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task AddAsync(VolunteerAssignment assignment)
        {
            _context.VolunteerAssignments.Add(assignment);
            await _context.SaveChangesAsync();
        }

        public async Task<VolunteerAssignment?> GetByDonationIdAsync(int donationId)
        {
            return await _context.VolunteerAssignments.FirstOrDefaultAsync(x => x.FoodDonationId == donationId);
        }

        public async Task<List<VolunteerAssignment>> GetByVolunteerIdAsync(int volunteerId)
        {
            return await _context.VolunteerAssignments
                .Include(x => x.FoodDonation)
                    .ThenInclude(d => d.AcceptedNgo)
                .Where(x => x.VolunteerId == volunteerId)
                .OrderByDescending(x => x.AssignedAtUtc)
                .ToListAsync();
        }

        public async Task<int> GetActiveAssignmentsCountForVolunteerAsync(int volunteerId)
        {
            return await _context.VolunteerAssignments.CountAsync(x => x.VolunteerId == volunteerId && x.DeliveredAtUtc == null);
        }

        public async Task SaveChangesAsync()
        {
            await _context.SaveChangesAsync();
        }
    }
}
