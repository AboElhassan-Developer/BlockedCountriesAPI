using static BlockedCountriesAPI.Common.Enums;

namespace BlockedCountriesAPI.Models.Entities
{
    public class BlockedCountry
    {
        public string CountryCode { get; set; } = string.Empty; // e.g. "US"
        public string CountryName { get; set; } = string.Empty;
        public BlockType Type { get; set; } = BlockType.Permanent;
        public DateTime? ExpiresAtUtc { get; set; }
    }
}
