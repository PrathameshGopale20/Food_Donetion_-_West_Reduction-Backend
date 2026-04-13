namespace Food_Backend.Models
{
    public enum UserRole
    {
        Donor = 1,
        NGO = 2,
        Volunteer = 3,
        Admin = 4
    }

    public enum DonationStatus
    {
        Posted = 1,
        Accepted = 2,
        Assigned = 3,
        Picked = 4,
        Delivered = 5
    }

    public enum UrgencyLevel
    {
        Low = 1,
        Medium = 2,
        High = 3,
        Critical = 4
    }
}
