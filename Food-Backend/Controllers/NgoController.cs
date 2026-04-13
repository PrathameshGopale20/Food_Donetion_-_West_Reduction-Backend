using Food_Backend.DTOs.Ngo;
using Food_Backend.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace Food_Backend.Controllers
{
    [ApiController]
    [Route("api/ngo")]
    public class NgoController : ControllerBase
    {
        private readonly IFoodDonationService _foodDonationService;

        public NgoController(IFoodDonationService foodDonationService)
        {
            _foodDonationService = foodDonationService;
        }

        [HttpPut("accept-food/{donationId}")]
        public async Task<IActionResult> AcceptFood(int donationId, [FromBody] AcceptFoodRequestDto request)
        {
            try
            {
                await _foodDonationService.AcceptFoodAsync(donationId, request.NgoUserId);
                return Ok(new { message = "Food accepted successfully." });
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new { message = ex.Message });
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
    }
}
