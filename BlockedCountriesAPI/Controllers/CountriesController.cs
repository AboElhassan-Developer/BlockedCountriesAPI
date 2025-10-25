using BlockedCountriesAPI.Common;
using BlockedCountriesAPI.Models.Requests;
using BlockedCountriesAPI.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace BlockedCountriesAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CountriesController : ControllerBase
    {
        private readonly ICountryBlockService _blockService;
        //  Blacklist for known invalid country codes
        // Note: Full ISO 3166-1 validation can be added if required
        private static readonly HashSet<string> InvalidCountryCodes = new(StringComparer.OrdinalIgnoreCase)
        {
            "XX", "ZZ", "AA", "XZ", "QQ", "00", "99" // Common test/invalid codes
        };

        public CountriesController(ICountryBlockService blockService)
        {
            _blockService = blockService;
        }

        [HttpPost("block")]
        public IActionResult BlockCountry([FromBody] BlockCountryRequest request)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);
            // Check blacklist
            if (InvalidCountryCodes.Contains(request.CountryCode))
            {
                return BadRequest(new { error = $"Invalid country code: '{request.CountryCode}'" });
            }

            var countryName = request.CountryName ?? request.CountryCode.ToUpper();
            var success = _blockService.BlockCountry(request.CountryCode, countryName);

            if (!success)
                return Conflict(new { error = "Country is already blocked" });

            return Ok(new { message = "Country blocked successfully" });
        }

        [HttpDelete("block/{countryCode}")]
        public IActionResult UnblockCountry(string countryCode)
        {
            if (string.IsNullOrEmpty(countryCode) || countryCode.Length != 2)
                return BadRequest(new { error = "Invalid country code (must be 2 characters)" });

            var success = _blockService.UnblockCountry(countryCode);

            if (!success)
                return NotFound(new { error = "Country is not blocked" });

            return Ok(new { message = "Country unblocked successfully" });
        }

        [HttpGet("blocked")]
        public IActionResult GetBlockedCountries(
            [FromQuery] int page = 1,
            [FromQuery] int pageSize = 10,
            [FromQuery] string search = null)
        {
            page = Math.Max(1, page);
            pageSize = Math.Clamp(pageSize, 1, 100);

            var result = _blockService.GetBlockedCountries(page, pageSize, search);
            return Ok(result);
        }

        [HttpPost("temporal-block")]
        public IActionResult TemporalBlock([FromBody] TemporalBlockRequest request)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            // Check blacklist
            if (InvalidCountryCodes.Contains(request.CountryCode))
            {
                return BadRequest(new { error = $"Invalid country code: '{request.CountryCode}'" });
            }
            var countryName = request.CountryCode.ToUpper();
            var success = _blockService.TemporalBlock(request.CountryCode, request.DurationMinutes, countryName);

            if (!success)
                return Conflict(new { error = "Country is already blocked" });

            return Ok(new
            {
                message = "Country temporarily blocked",
                countryCode = request.CountryCode.ToUpper(),
                expiresAt = DateTime.UtcNow.AddMinutes(request.DurationMinutes)
            });
        }
    }
}