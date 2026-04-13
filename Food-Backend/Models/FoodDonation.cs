using System.ComponentModel.DataAnnotations.Schema;

namespace Food_Backend.Models
{
    public class FoodDonation
    {
        public int Id { get; set; }
        public string FoodName { get; set; } = null!;
        public decimal QuantityKg { get; set; }
        public string FoodType { get; set; } = null!;
        public string LocationAddress { get; set; } = null!;
        public decimal Latitude { get; set; }
        public decimal Longitude { get; set; }
        public decimal CurrentTemperatureCelsius { get; set; }
        public DonationStatus Status { get; set; } = DonationStatus.Posted;
        public DateTime ExpiresAtUtc { get; set; }
        public UrgencyLevel UrgencyLevel { get; set; }
        public int DonorId { get; set; }
        public User Donor { get; set; } = null!;
        public int? AcceptedNgoId { get; set; }
        public DateTime? AcceptedAtUtc { get; set; }
        public int? AssignedVolunteerId { get; set; }
        public User? AssignedVolunteer { get; set; }
        // Alias to match API/business naming "AcceptedByNgoId" without breaking existing schema.
        [NotMapped]
        public int? AcceptedByNgoId
        {
            get => AcceptedNgoId;
            set => AcceptedNgoId = value;
        }
        public User? AcceptedNgo { get; set; }
        public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;

        public VolunteerAssignment? VolunteerAssignment { get; set; }
        public ImpactMetric? ImpactMetric { get; set; }
    }
}
