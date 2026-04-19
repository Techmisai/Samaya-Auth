using Microsoft.AspNetCore.Mvc;

namespace iucs.authentication.api.Controllers
{
    [ApiController]
    [Route("api/system")]
    public class SystemController : ControllerBase
    {
        private const string APP_VERSION = "1.0.2";

        [HttpGet("version")]
        public IActionResult GetVersion()
        {
            return Ok(new { version = APP_VERSION });
        }
    }
}