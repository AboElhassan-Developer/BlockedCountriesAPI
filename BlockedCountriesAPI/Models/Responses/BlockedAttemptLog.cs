namespace BlockedCountriesAPI.Models.Responses
{
    public class BlockedAttemptLog
    {
        public string Ip { get; set; } = string.Empty;
        public DateTime TimestampUtc { get; set; }
        public string CountryCode { get; set; } = string.Empty;
        public bool IsBlocked { get; set; }
        public string? UserAgent { get; set; }
    }
}
