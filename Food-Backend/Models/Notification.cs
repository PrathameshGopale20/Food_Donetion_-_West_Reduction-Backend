namespace Food_Backend.Models
{
    public class Notification
    {
        public int Id { get; set; }
        public int UserId { get; set; }
        public User User { get; set; } = null!;
        public string Message { get; set; } = null!;
        public bool IsRead { get; set; }
        public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;

        /// <summary>
        /// Optional grouping key for de-duplication (e.g. "ExpiryAlert").
        /// </summary>
        public string? Type { get; set; }

        /// <summary>
        /// Optional related entity id (e.g. FoodDonationId).
        /// </summary>
        public int? RelatedEntityId { get; set; }
    }
}
