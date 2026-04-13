using Food_Backend.Models;

namespace Food_Backend.DTOs.User
{
    public class UserLocationDto
    {
        public int Id { get; set; }
        public string FullName { get; set; } = string.Empty;
        public UserRole Role { get; set; }
        public decimal Latitude { get; set; }
        public decimal Longitude { get; set; }
    }
}
