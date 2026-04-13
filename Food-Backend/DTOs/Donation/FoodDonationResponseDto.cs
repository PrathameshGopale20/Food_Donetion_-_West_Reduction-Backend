namespace Food_Backend.DTOs.Donation
{
    public class FoodDonationResponseDto
    {
        public int Id { get; set; }
        public string FoodName { get; set; } = null!;
        public decimal QuantityKg { get; set; }
        public string FoodType { get; set; } = null!;
        public string LocationAddress { get; set; } = null!;
        public decimal Latitude { get; set; }
        public decimal Longitude { get; set; }
        public string Status { get; set; } = null!;
        public DateTime ExpiresAtUtc { get; set; }
        public string UrgencyLevel { get; set; } = null!;
        public int? AcceptedByNgoId { get; set; }
        public DateTime? AcceptedAtUtc { get; set; }
        public DateTime CreatedAtUtc { get; set; }
        public string? AcceptedNgoName { get; set; }
        public string? DonorName { get; set; }
        public int? AssignedVolunteerId { get; set; }
    }
}
