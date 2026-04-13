namespace Food_Backend.DTOs.Ngo
{
    public class NgoProfileResponseDto
    {
        public int NgoUserId { get; set; }
        public string NgoName { get; set; } = null!;
        public decimal CapacityPerDayKg { get; set; }
        public decimal CurrentLoadKg { get; set; }
        public decimal Latitude { get; set; }
        public decimal Longitude { get; set; }
        public decimal ServiceRadiusKm { get; set; }
    }
}
