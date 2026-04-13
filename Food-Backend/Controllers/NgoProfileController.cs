using System.Security.Claims;
using Food_Backend.DTOs.Ngo;
using Food_Backend.Interfaces;
using Food_Backend.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Food_Backend.Controllers
{
    [ApiController]
    [Route("api/ngo-profiles")]
    public class NgoProfileController : ControllerBase
    {
        private readonly INGOProfileService _ngoProfileService;

        public NgoProfileController(INGOProfileService ngoProfileService)
        {
            _ngoProfileService = ngoProfileService;
        }

        /// <summary>
        /// Admin must send <c>NgoUserId</c> = database Id of a user with role NGO.
        /// NGO may omit <c>NgoUserId</c> or send 0 to create a profile for the logged-in account.
        /// </summary>
        [HttpPost]
        [Authorize(Roles = "Admin,NGO")]
        public async Task<IActionResult> Create([FromBody] CreateNgoProfileRequestDto request)
        {
            var role = User.FindFirstValue(ClaimTypes.Role) ?? string.Empty;
            var isAdmin = string.Equals(role, UserRole.Admin.ToString(), StringComparison.OrdinalIgnoreCase);
            var isNgo = string.Equals(role, UserRole.NGO.ToString(), StringComparison.OrdinalIgnoreCase);
            _ = int.TryParse(User.FindFirstValue(ClaimTypes.NameIdentifier), out var callerId);

            int ngoUserId;
            if (request.NgoUserId > 0)
            {
                if (isNgo && request.NgoUserId != callerId)
                {
                    return BadRequest(new { message = "NGO accounts may only create a profile for their own user Id." });
                }

                ngoUserId = request.NgoUserId;
            }
            else
            {
                if (isAdmin)
                {
                    return BadRequest(new
                    {
                        message =
                            "As Admin, set NgoUserId in the JSON body to the Users.Id of an account registered with role NGO (create that user first via POST /api/auth/register with role NGO)."
                    });
                }

                if (isNgo && callerId > 0)
                {
                    ngoUserId = callerId;
                }
                else
                {
                    return BadRequest(new { message = "Log in as an NGO user, or provide a positive NgoUserId." });
                }
            }

            var effective = new CreateNgoProfileRequestDto
            {
                NgoUserId = ngoUserId,
                CapacityPerDayKg = request.CapacityPerDayKg,
                CurrentLoadKg = request.CurrentLoadKg,
                Latitude = request.Latitude,
                Longitude = request.Longitude,
                ServiceRadiusKm = request.ServiceRadiusKm
            };

            try
            {
                await _ngoProfileService.CreateProfileAsync(effective);
                return Ok(new { message = "NGO profile created successfully." });
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            return Ok(await _ngoProfileService.GetAllAsync());
        }
    }
}
