using Food_Backend.DTOs.Admin;
using Food_Backend.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace Food_Backend.Controllers
{
    [ApiController]
    [Route("api/admin")]
    public class AdminController : ControllerBase
    {
        private readonly IAdminService _adminService;

        public AdminController(IAdminService adminService)
        {
            _adminService = adminService;
        }

        [HttpGet("dashboard")]
        public async Task<IActionResult> GetDashboard([FromQuery] AdminDashboardQueryDto query)
        {
            return Ok(await _adminService.GetDashboardAsync(query));
        }

        [HttpGet("analytics")]
        public async Task<IActionResult> GetAnalytics([FromQuery] AdminDashboardQueryDto query)
        {
            return Ok(await _adminService.GetAnalyticsAsync(query));
        }

        [HttpGet("urgent-food")]
        public async Task<IActionResult> GetUrgentFood([FromQuery] AdminDashboardQueryDto query)
        {
            return Ok(await _adminService.GetUrgentFoodAsync(query));
        }
    }
}
