namespace BlockedCountriesAPI.Configuration
{
    public class GeolocationApiSettings
    {
        public string Provider { get; set; } = "IPGeolocation";
        public string BaseUrl { get; set; } = string.Empty;
        public string ApiKey { get; set; } = string.Empty;
    }
}