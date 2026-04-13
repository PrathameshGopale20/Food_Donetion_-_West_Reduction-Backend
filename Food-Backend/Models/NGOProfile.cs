namespace Food_Backend.Models
{
    public class NGOProfile
    {
        public int Id { get; set; }
        public int UserId { get; set; }
        public User User { get; set; } = null!;
        public decimal CapacityPerDayKg { get; set; }
        public decimal CurrentLoadKg { get; set; }
        public decimal Latitude { get; set; }
        public decimal Longitude { get; set; }
        public decimal ServiceRadiusKm { get; set; } = 25;
    }
}
