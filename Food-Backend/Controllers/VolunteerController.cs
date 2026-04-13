using Food_Backend.DTOs.Volunteer;
using Food_Backend.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace Food_Backend.Controllers
{
    [Route("api/volunteer")]
    [ApiController]
    public class VolunteerController : ControllerBase
    {
        private readonly IFoodDonationService _foodDonationService;

        public VolunteerController(IFoodDonationService foodDonationService)
        {
            _foodDonationService = foodDonationService;
        }

        [HttpGet("tasks/{volunteerUserId}")]
        public async Task<IActionResult> GetTasks(int volunteerUserId)
        {
            try
            {
                return Ok(await _foodDonationService.GetVolunteerTasksAsync(volunteerUserId));
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        /// <summary>
        /// All non-delivered donations (Posted → Picked) so volunteers can see the full pipeline / what NGOs may still accept.
        /// </summary>
        [HttpGet("active-food/{volunteerUserId}")]
        public async Task<IActionResult> GetActiveFoodBoard(int volunteerUserId)
        {
            try
            {
                return Ok(await _foodDonationService.GetVolunteerActiveFoodBoardAsync(volunteerUserId));
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        [HttpPost("assign/{donationId}")]
        public async Task<IActionResult> AssignVolunteer(int donationId, [FromBody] AssignVolunteerRequestDto request)
        {
            try
            {
                await _foodDonationService.AssignVolunteerAsync(donationId, request);
                return Ok(new { message = "Volunteer assigned successfully." });
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        [HttpPost("assign")]
        public async Task<IActionResult> AssignVolunteer([FromBody] AssignVolunteerRequestDto request)
        {
            try
            {
                await _foodDonationService.AssignVolunteerAsync(request.FoodDonationId, request);
                return Ok(new { message = "Volunteer assigned successfully." });
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        [HttpPut("status/{donationId}")]
        public async Task<IActionResult> UpdateDeliveryStatus(int donationId, [FromBody] UpdateDeliveryStatusRequestDto request)
        {
            try
            {
                await _foodDonationService.UpdateDeliveryStatusAsync(donationId, request);
                return Ok(new { message = "Delivery status updated successfully." });
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        [HttpPost("update-status")]
        public async Task<IActionResult> UpdateDeliveryStatus([FromBody] UpdateDeliveryStatusRequestDto request)
        {
            try
            {
                await _foodDonationService.UpdateDeliveryStatusAsync(request.FoodDonationId, request);
                return Ok(new { message = "Delivery status updated successfully." });
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }
    }
}
