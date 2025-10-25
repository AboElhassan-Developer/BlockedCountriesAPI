namespace BlockedCountriesAPI.Models.Entities
{
    public class TemporalBlock
    {
        public string CountryCode { get; set; } = string.Empty;
        public DateTime ExpiresAtUtc { get; set; }
    }
}
