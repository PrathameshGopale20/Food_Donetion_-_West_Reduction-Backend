using Food_Backend.DTOs.Donation;
using Food_Backend.DTOs.Ngo;
using Food_Backend.DTOs.Volunteer;
using Food_Backend.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace Food_Backend.Controllers
{
    [ApiController]
    [Route("api/food")]
    public class FoodApiController : ControllerBase
    {
        private readonly IFoodDonationService _foodDonationService;

        public FoodApiController(IFoodDonationService foodDonationService)
        {
            _foodDonationService = foodDonationService;
        }

        [HttpPost("add")]
        public async Task<IActionResult> AddFood([FromBody] AddFoodDonationRequestDto request, [FromQuery] int donorUserId)
        {
            try
            {
                return Ok(await _foodDonationService.AddFoodAsync(request, donorUserId));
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

        [HttpGet("list")]
        public async Task<IActionResult> ListAvailableFood()
        {
            return Ok(await _foodDonationService.GetAvailableFoodAsync());
        }

        [HttpGet("my-donations/{donorUserId}")]
        public async Task<IActionResult> MyDonations(int donorUserId)
        {
            try
            {
                return Ok(await _foodDonationService.GetDonationsByDonorAsync(donorUserId));
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        /// <summary>
        /// Same data as GET /api/volunteer/active-food/{id}; exposed under /api/food for stable routing.
        /// </summary>
        [HttpGet("volunteer-pipeline/{volunteerUserId}")]
        public async Task<IActionResult> VolunteerPipeline(int volunteerUserId)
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

        [HttpGet("accepted-by-ngo/{ngoId}")]
        public async Task<IActionResult> AcceptedByNgo(int ngoId)
        {
            return Ok(await _foodDonationService.GetAcceptedFoodByNgoAsync(ngoId));
        }

        [HttpGet("{donationId}/recommended-ngo")]
        public async Task<IActionResult> RecommendedNgo(int donationId)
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

        [HttpPost("accept")]
        public async Task<IActionResult> AcceptFood([FromBody] AcceptFoodAliasDto request)
        {
            try
            {
                await _foodDonationService.AcceptFoodAsync(request.DonationId, request.NgoUserId);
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

        [HttpPost("update-status")]
        public async Task<IActionResult> UpdateStatus([FromBody] UpdateDeliveryStatusRequestDto request, [FromQuery] int donationId)
        {
            try
            {
                request.FoodDonationId = donationId;
                await _foodDonationService.UpdateDeliveryStatusAsync(donationId, request);
                return Ok(new { message = "Delivery status updated successfully." });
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

    public class AcceptFoodAliasDto
    {
        public int DonationId { get; set; }
        public int NgoUserId { get; set; }
    }
}
