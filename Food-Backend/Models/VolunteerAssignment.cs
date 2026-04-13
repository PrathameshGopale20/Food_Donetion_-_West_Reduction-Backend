namespace Food_Backend.Models
{
    public class VolunteerAssignment
    {
        public int Id { get; set; }
        public int FoodDonationId { get; set; }
        public FoodDonation FoodDonation { get; set; } = null!;
        public int VolunteerId { get; set; }
        public User Volunteer { get; set; } = null!;
        public int? AssignedByUserId { get; set; }
        public string AssignmentMode { get; set; } = "Auto";
        public string Status { get; set; } = "Assigned";
        public DateTime AssignedAtUtc { get; set; } = DateTime.UtcNow;
        [System.ComponentModel.DataAnnotations.Schema.NotMapped]
        public DateTime AssignedAt
        {
            get => AssignedAtUtc;
            set => AssignedAtUtc = value;
        }
        public DateTime? PickedAtUtc { get; set; }
        public DateTime? DeliveredAtUtc { get; set; }
    }
}
