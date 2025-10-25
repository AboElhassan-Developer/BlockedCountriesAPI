using BlockedCountriesAPI.Models;
using BlockedCountriesAPI.Models.Entities;
using BlockedCountriesAPI.Models.Responses;

namespace BlockedCountriesAPI.Services.Interfaces
{
    public interface ICountryBlockService
    {
        bool BlockCountry(string countryCode, string countryName = "");
        bool UnblockCountry(string countryCode);
        IEnumerable<BlockedCountry> GetBlockedCountries();
        PaginatedResponse<BlockedCountry> GetBlockedCountries(int page, int pageSize, string search = null);
        bool IsBlocked(string countryCode);
        bool IsCountryBlocked(string countryCode);
        bool TemporalBlock(string countryCode, int minutes, string countryName = "");
        void CleanupExpiredTemporal();
    }
}
