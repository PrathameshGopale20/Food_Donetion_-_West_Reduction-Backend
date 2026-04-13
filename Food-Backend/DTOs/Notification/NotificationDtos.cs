namespace Food_Backend.DTOs.Notification
{
    public class NotificationResponseDto
    {
        public int Id { get; set; }
        public string Message { get; set; } = string.Empty;
        public bool IsRead { get; set; }
        public DateTime CreatedAtUtc { get; set; }
        public string? Type { get; set; }
        public int? RelatedEntityId { get; set; }
    }

    public class CreateNotificationRequestDto
    {
        public int UserId { get; set; }
        public string Message { get; set; } = string.Empty;
        public string? Type { get; set; }
        public int? RelatedEntityId { get; set; }
    }
}
