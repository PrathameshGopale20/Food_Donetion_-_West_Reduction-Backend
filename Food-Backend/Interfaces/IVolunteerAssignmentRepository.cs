using Food_Backend.Models;

namespace Food_Backend.Interfaces
{
    public interface IVolunteerAssignmentRepository
    {
        Task AddAsync(VolunteerAssignment assignment);
        Task<VolunteerAssignment?> GetByDonationIdAsync(int donationId);
        Task<List<VolunteerAssignment>> GetByVolunteerIdAsync(int volunteerId);
        Task<int> GetActiveAssignmentsCountForVolunteerAsync(int volunteerId);
        Task SaveChangesAsync();
    }
}
