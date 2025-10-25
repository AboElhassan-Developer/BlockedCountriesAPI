using BlockedCountriesAPI.Common;
using BlockedCountriesAPI.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace BlockedCountriesAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class LogsController : ControllerBase
    {
        private readonly IBlockedAttemptLogger _logger;

        public LogsController(IBlockedAttemptLogger logger)
        {
            _logger = logger;
        }

        [HttpGet("blocked-attempts")]
        public IActionResult GetBlockedAttempts(
            [FromQuery] int page = Constants.DefaultPage,
            [FromQuery] int pageSize = Constants.DefaultPageSize)
        {
            page = Math.Max(1, page);
            pageSize = Math.Clamp(pageSize, 1, Constants.MaxPageSize);

            var result = _logger.GetBlockedAttempts(page, pageSize);
            return Ok(result);
        }
    }
}