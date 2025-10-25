namespace BlockedCountriesAPI.Models.Responses
{
    public class IpLookupResponse
    {
        public string Ip { get; set; } = string.Empty;
        public string CountryCode { get; set; } = string.Empty;
        public string CountryName { get; set; } = string.Empty;
        public string? Isp { get; set; }
    }
}
