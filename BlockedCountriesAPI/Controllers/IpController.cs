using BlockedCountriesAPI.Common;
using BlockedCountriesAPI.Models.Responses;
using BlockedCountriesAPI.Services.Interfaces;
using BlockedCountriesAPI.Validators;
using Microsoft.AspNetCore.Mvc;

namespace BlockedCountriesAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class IpController : ControllerBase
    {
        private readonly IGeolocationService _geoService;
        private readonly ICountryBlockService _blockService;
        private readonly IBlockedAttemptLogger _logger;

        public IpController(
            IGeolocationService geoService,
            ICountryBlockService blockService,
            IBlockedAttemptLogger logger)
        {
            _geoService = geoService;
            _blockService = blockService;
            _logger = logger;
        }

        [HttpGet("lookup")]
        public async Task<IActionResult> LookupIp([FromQuery] string ipAddress = null)
        {
            ipAddress = NormalizeIpAddress(ipAddress);

            if (!IpAddressValidator.IsValid(ipAddress))
                return BadRequest(new { error = "Invalid IP address format" });

            try
            {
                var result = await _geoService.LookupIpAsync(ipAddress);

                if (string.IsNullOrEmpty(result.CountryCode))
                    return BadRequest(new { error = "Unable to determine country from IP" });

                return Ok(result);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { error = "Geolocation service error", details = ex.Message });
            }
        }

        [HttpGet("check-block")]
        public async Task<IActionResult> CheckBlock()
        {
            var ipAddress = NormalizeIpAddress(null);
            var userAgent = HttpContext.Request.Headers.UserAgent.ToString();

            try
            {
                var geoData = await _geoService.LookupIpAsync(ipAddress);

                if (string.IsNullOrEmpty(geoData.CountryCode))
                    return BadRequest(new { error = "Unable to determine country from IP" });

                var isBlocked = _blockService.IsCountryBlocked(geoData.CountryCode);

                _logger.LogAttempt(new BlockedAttemptLog
                {
                    Ip = ipAddress,
                    TimestampUtc = DateTime.UtcNow,
                    CountryCode = geoData.CountryCode,
                    IsBlocked = isBlocked,
                    UserAgent = userAgent
                });

                return Ok(new
                {
                    ip = ipAddress,
                    country = geoData.CountryName,
                    countryCode = geoData.CountryCode,
                    isBlocked,
                    message = isBlocked ? "Access blocked" : "Access allowed"
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { error = "Service error", details = ex.Message });
            }
        }

        private string NormalizeIpAddress(string ipAddress)
        {
            // Use provided IP or get from request
            if (string.IsNullOrEmpty(ipAddress))
                ipAddress = HttpContext.Connection.RemoteIpAddress?.ToString();

            // Handle IPv6 localhost
            if (ipAddress == "::1")
                ipAddress = "127.0.0.1";

            // Handle IPv6-mapped IPv4
            if (ipAddress?.StartsWith("::ffff:") == true)
                ipAddress = ipAddress.Replace("::ffff:", "");

            // Use test IP for localhost
            if (ipAddress == "127.0.0.1" || ipAddress == "localhost")
                ipAddress = Constants.DefaultTestIp;

            return ipAddress;
        }
    }
}