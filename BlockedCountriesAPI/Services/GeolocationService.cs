using BlockedCountriesAPI.Configuration;
using BlockedCountriesAPI.Models.Responses;
using BlockedCountriesAPI.Services.Interfaces;
using Microsoft.Extensions.Options;
using Newtonsoft.Json.Linq;

namespace BlockedCountriesAPI.Services
{
    public class GeolocationService : IGeolocationService
    {
        private readonly IHttpClientFactory _httpClientFactory;
        private readonly GeolocationApiSettings _settings;
        private readonly ILogger<GeolocationService> _logger;

        public GeolocationService(
            IHttpClientFactory httpClientFactory,
            IOptions<GeolocationApiSettings> options,
            ILogger<GeolocationService> logger)
        {
            _httpClientFactory = httpClientFactory;
            _settings = options.Value;
            _logger = logger;
        }

        public async Task<IpLookupResponse> LookupIpAsync(string ip)
        {
            var client = _httpClientFactory.CreateClient();
            client.Timeout = TimeSpan.FromSeconds(10);

            try
            {
                var url = BuildApiUrl(ip);

                _logger.LogInformation("Fetching geolocation for IP: {Ip}", ip);

                var response = await client.GetAsync(url);
                response.EnsureSuccessStatusCode();

                var json = await response.Content.ReadAsStringAsync();
                var data = JObject.Parse(json);

                return ParseResponse(data, ip);
            }
            catch (HttpRequestException ex)
            {
                _logger.LogError(ex, "HTTP error for IP: {Ip}", ip);
                throw new Exception($"Failed to lookup IP: {ex.Message}", ex);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error looking up IP: {Ip}", ip);
                throw;
            }
        }

        private string BuildApiUrl(string ip)
        {
            var baseUrl = _settings.BaseUrl.TrimEnd('/');
            var provider = _settings.Provider?.ToLowerInvariant();

            return provider switch
            {
                "ipapi" => $"{baseUrl}/{ip}/json/",
                "ipgeolocation" => $"{baseUrl}/ipgeo?apiKey={_settings.ApiKey}&ip={ip}",
                _ => throw new NotSupportedException($"Unsupported provider: {_settings.Provider}")
            };
        }

        private IpLookupResponse ParseResponse(JObject data, string ip)
        {
            var provider = _settings.Provider?.ToLowerInvariant();

            return provider switch
            {
                "ipapi" => new IpLookupResponse
                {
                    Ip = data["ip"]?.ToString() ?? ip,
                    CountryCode = data["country_code"]?.ToString() ?? string.Empty,
                    CountryName = data["country_name"]?.ToString() ?? string.Empty,
                    Isp = data["org"]?.ToString() ?? string.Empty
                },
                _ => new IpLookupResponse // Default: ipgeolocation
                {
                    Ip = data["ip"]?.ToString() ?? ip,
                    CountryCode = data["country_code2"]?.ToString() ?? string.Empty,
                    CountryName = data["country_name"]?.ToString() ?? string.Empty,
                    Isp = data["isp"]?.ToString() ?? string.Empty
                }
            };
        }
    }
}