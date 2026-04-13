namespace Food_Backend.DTOs.Donation
{
    public class AddFoodDonationRequestDto
    {
        public string FoodName { get; set; } = null!;
        public decimal QuantityKg { get; set; }
        public string FoodType { get; set; } = null!;
        public string LocationAddress { get; set; } = null!;
        public decimal Latitude { get; set; }
        public decimal Longitude { get; set; }
        public decimal CurrentTemperatureCelsius { get; set; }
    }
}
