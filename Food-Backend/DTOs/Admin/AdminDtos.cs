namespace Food_Backend.DTOs.Admin
{
    public class AdminDashboardQueryDto
    {
        public DateTime? FromDateUtc { get; set; }
        public DateTime? ToDateUtc { get; set; }
        public string? Status { get; set; }
        public string? Location { get; set; }
    }

    public class AdminDashboardSummaryDto
    {
        public int TotalDonations { get; set; }
        public int TotalDeliveries { get; set; }
        public int ActiveNgosCount { get; set; }
        public int ActiveVolunteersCount { get; set; }
    }

    public class AdminDashboardRowDto
    {
        public int DonationId { get; set; }
        public string FoodName { get; set; } = string.Empty;
        public decimal QuantityKg { get; set; }
        public string DonorName { get; set; } = string.Empty;
        public string? NgoName { get; set; }
        public string? VolunteerName { get; set; }
        public string PickupLocation { get; set; } = string.Empty;
        public string? DeliveryLocation { get; set; }
        public string Status { get; set; } = string.Empty;
        public DateTime CreatedAtUtc { get; set; }
        public DateTime? DeliveredAtUtc { get; set; }
        public decimal PickupLatitude { get; set; }
        public decimal PickupLongitude { get; set; }
        public decimal? NgoLatitude { get; set; }
        public decimal? NgoLongitude { get; set; }
        public string UrgencyLevel { get; set; } = string.Empty;
        public double? DonorToNgoKm { get; set; }
    }

    public class AdminDashboardResponseDto
    {
        public AdminDashboardSummaryDto Summary { get; set; } = new();
        public List<AdminDashboardRowDto> Rows { get; set; } = new();
    }

    public class DailyAdminAnalyticsDto
    {
        public DateTime DateUtc { get; set; }
        public int DonationsCount { get; set; }
        public int DeliveriesCount { get; set; }
    }

    public class AdminAnalyticsResponseDto
    {
        public List<DailyAdminAnalyticsDto> DailyStats { get; set; } = new();
        public int PostedCount { get; set; }
        public int AcceptedCount { get; set; }
        public int AssignedCount { get; set; }
        public int PickedCount { get; set; }
        public int DeliveredCount { get; set; }
    }

    public class UrgentFoodResponseDto
    {
        public int DonationId { get; set; }
        public string FoodName { get; set; } = string.Empty;
        public decimal QuantityKg { get; set; }
        public string Location { get; set; } = string.Empty;
        public string DonorName { get; set; } = string.Empty;
        public string UrgencyLevel { get; set; } = string.Empty;
        public DateTime ExpiresAtUtc { get; set; }
        public string Status { get; set; } = string.Empty;
    }
}
