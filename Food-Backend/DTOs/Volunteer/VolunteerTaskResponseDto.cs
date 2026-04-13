namespace Food_Backend.DTOs.Volunteer
{
    public class VolunteerTaskResponseDto
    {
        public int AssignmentId { get; set; }
        public int FoodDonationId { get; set; }
        public string FoodName { get; set; } = null!;
        public decimal QuantityKg { get; set; }
        public string FoodType { get; set; } = null!;
        public string LocationAddress { get; set; } = null!;
        public string Status { get; set; } = null!;
        public DateTime ExpiresAtUtc { get; set; }
        public string UrgencyLevel { get; set; } = null!;
        public decimal Latitude { get; set; }
        public decimal Longitude { get; set; }
        public int? AcceptedNgoId { get; set; }
        public string? AcceptedNgoName { get; set; }
        public decimal? NgoLatitude { get; set; }
        public decimal? NgoLongitude { get; set; }
    }
}
