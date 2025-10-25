using BlockedCountriesAPI.Models;
using BlockedCountriesAPI.Models.Entities;

namespace BlockedCountriesAPI.Repositories.Interfaces
{
    public interface IBlockedCountryRepository
    {
        bool Add(BlockedCountry country);
        bool Remove(string countryCode);
        bool TryGet(string countryCode, out BlockedCountry? country);
        IEnumerable<BlockedCountry> GetAll();
        void AddOrUpdate(BlockedCountry country);
        void RemoveExpiredTemporalBlocks();
    }
}
