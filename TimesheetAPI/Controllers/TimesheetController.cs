using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace TimesheetAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class TimesheetController : ControllerBase
    {
        [HttpGet]
        [Authorize]
        public IActionResult GetTimesheet()
        {
            return Ok(new { message = "This is a secured API." });
        }
    }
}
