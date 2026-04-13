namespace Food_Backend.DTOs.Volunteer
{
    public class UpdateDeliveryStatusRequestDto
    {
        public int FoodDonationId { get; set; }
        public string Status { get; set; } = null!;
        public int? VolunteerUserId { get; set; }
    }
}
