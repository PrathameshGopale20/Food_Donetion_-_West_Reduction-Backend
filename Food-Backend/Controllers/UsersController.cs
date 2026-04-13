using System.Security.Claims;
using Food_Backend.DTOs.User;
using Food_Backend.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Food_Backend.Controllers
{
    [ApiController]
    [Authorize]
    public class UsersController : ControllerBase
    {
        private readonly IUserRepository _users;

        public UsersController(IUserRepository users)
        {
            _users = users;
        }

        [HttpGet("api/users/me/location")]
        public async Task<IActionResult> GetMyLocation()
        {
            var userId = GetCurrentUserId();
            if (userId == null)
            {
                return Unauthorized(new { message = "Invalid token." });
            }

            var user = await _users.GetByIdAsync(userId.Value);
            if (user == null)
            {
                return NotFound(new { message = "User not found." });
            }

            return Ok(new UserLocationDto
            {
                Id = user.Id,
                FullName = user.FullName,
                Role = user.Role,
                Latitude = user.Latitude,
                Longitude = user.Longitude
            });
        }

        [HttpGet("api/users/{userId}/location")]
        public async Task<IActionResult> GetUserLocation(int userId)
        {
            var user = await _users.GetByIdAsync(userId);
            if (user == null)
            {
                return NotFound(new { message = "User not found." });
            }

            return Ok(new UserLocationDto
            {
                Id = user.Id,
                FullName = user.FullName,
                Role = user.Role,
                Latitude = user.Latitude,
                Longitude = user.Longitude
            });
        }

        private int? GetCurrentUserId()
        {
            var raw = User.FindFirstValue(ClaimTypes.NameIdentifier);
            return int.TryParse(raw, out var id) ? id : null;
        }
    }
}
