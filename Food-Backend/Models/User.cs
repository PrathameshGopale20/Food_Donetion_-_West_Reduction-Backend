namespace Food_Backend.Models
{
    public class User
    {
        public int Id { get; set; }
        public string FullName { get; set; } = null!;
        public string Email { get; set; } = null!;
        public string PasswordHash { get; set; } = null!;
        public UserRole Role { get; set; } = UserRole.Donor;
        public decimal Latitude { get; set; }
        public decimal Longitude { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public NGOProfile? NGOProfile { get; set; }
        public ICollection<FoodDonation> DonorFoodDonations { get; set; } = new List<FoodDonation>();
        public ICollection<FoodDonation> AcceptedFoodDonations { get; set; } = new List<FoodDonation>();
        public ICollection<VolunteerAssignment> VolunteerAssignments { get; set; } = new List<VolunteerAssignment>();
    }
}
