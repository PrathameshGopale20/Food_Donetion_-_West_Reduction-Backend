using Food_Backend.DTOs.Donation;
using Food_Backend.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace Food_Backend.Controllers
{
    [ApiController]
    [Route("api/food-donations")]
    public class FoodDonationsController : ControllerBase
    {
        private readonly IFoodDonationService _foodDonationService;

        public FoodDonationsController(IFoodDonationService foodDonationService)
        {
            _foodDonationService = foodDonationService;
        }

        [HttpPost]
        public async Task<IActionResult> AddFood([FromBody] AddFoodDonationRequestDto request, [FromQuery] int donorUserId)
        {
            try
            {
                var result = await _foodDonationService.AddFoodAsync(request, donorUserId);
                return Ok(result);
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        [HttpGet("available")]
        public async Task<IActionResult> GetAvailableFood()
        {
            return Ok(await _foodDonationService.GetAvailableFoodAsync());
        }

        [HttpGet("{donationId}/recommended-ngo")]
        public async Task<IActionResult> GetRecommendedNgo(int donationId)
        {
            try
            {
                return Ok(await _foodDonationService.GetRecommendedNgoAsync(donationId));
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }
    }
}
