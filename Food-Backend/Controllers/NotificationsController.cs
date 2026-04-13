using System.Security.Claims;
using Food_Backend.DTOs.Notification;
using Food_Backend.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Food_Backend.Controllers
{
    [ApiController]
    [Authorize]
    [Route("api/notifications")]
    public class NotificationsController : ControllerBase
    {
        private readonly INotificationService _notificationService;

        public NotificationsController(INotificationService notificationService)
        {
            _notificationService = notificationService;
        }

        [HttpGet("{userId}")]
        public async Task<IActionResult> GetForUser(int userId)
        {
            if (!CanAccessUserNotifications(userId))
            {
                return Forbid();
            }

            return Ok(await _notificationService.GetForUserAsync(userId));
        }

        [HttpPost("create")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Create([FromBody] CreateNotificationRequestDto dto)
        {
            await _notificationService.CreateAsync(dto);
            return Ok(new { message = "Notification created." });
        }

        [HttpPost("mark-read")]
        public async Task<IActionResult> MarkRead([FromQuery] int userId)
        {
            if (!CanAccessUserNotifications(userId))
            {
                return Forbid();
            }

            await _notificationService.MarkAllReadAsync(userId);
            return Ok(new { message = "Notifications marked read." });
        }

        private bool CanAccessUserNotifications(int userId)
        {
            if (User.IsInRole("Admin"))
            {
                return true;
            }

            var raw = User.FindFirstValue(ClaimTypes.NameIdentifier);
            return int.TryParse(raw, out var currentUserId) && currentUserId == userId;
        }
    }
}
