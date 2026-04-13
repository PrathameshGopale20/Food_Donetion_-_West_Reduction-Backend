using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Food_Backend.Controllers
{
    [ApiController]
    [Route("api")]
    public class HealthController : ControllerBase
    {
        /// <summary>Quick connectivity check from the browser (no auth). Returns plain text.</summary>
        [HttpGet("health")]
        [AllowAnonymous]
        [Produces("text/plain")]
        public ContentResult Get() =>
            Content("API is running", "text/plain; charset=utf-8");
    }
}
