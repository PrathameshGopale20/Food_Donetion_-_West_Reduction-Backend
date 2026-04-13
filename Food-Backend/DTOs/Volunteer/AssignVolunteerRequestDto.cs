namespace Food_Backend.DTOs.Volunteer
{
    public class AssignVolunteerRequestDto
    {
        public int FoodDonationId { get; set; }
        public string Mode { get; set; } = "Auto";
        public int? VolunteerUserId { get; set; }
        public int? AssignedByUserId { get; set; }
    }
}
