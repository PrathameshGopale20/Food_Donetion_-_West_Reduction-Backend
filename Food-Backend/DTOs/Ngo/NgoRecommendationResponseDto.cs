namespace Food_Backend.DTOs.Ngo
{
    public class NgoRecommendationResponseDto
    {
        public int NgoUserId { get; set; }
        public string NgoName { get; set; } = null!;
        public decimal DistanceKm { get; set; }
        public decimal RemainingCapacityKg { get; set; }
        public decimal MatchScore { get; set; }
        public string Reason { get; set; } = null!;
    }
}
