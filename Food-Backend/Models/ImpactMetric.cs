namespace Food_Backend.Models
{
    public class ImpactMetric
    {
        public int Id { get; set; }
        public int FoodDonationId { get; set; }
        public FoodDonation FoodDonation { get; set; } = null!;
        public decimal FoodSavedKg { get; set; }
        public int PeopleServedApprox { get; set; }
        public DateTime DeliveryCompletedAtUtc { get; set; } = DateTime.UtcNow;
    }
}
