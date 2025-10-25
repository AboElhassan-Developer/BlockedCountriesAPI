using BlockedCountriesAPI.Models;
using BlockedCountriesAPI.Models.Entities;
using BlockedCountriesAPI.Repositories.Interfaces;
using System.Collections.Concurrent;

namespace BlockedCountriesAPI.Repositories
{
    public class BlockedCountryRepository : IBlockedCountryRepository
    {
        private readonly ConcurrentDictionary<string, BlockedCountry> _dict =
            new(StringComparer.OrdinalIgnoreCase);

        public bool Add(BlockedCountry country)
        {
            return _dict.TryAdd(country.CountryCode.ToUpperInvariant(), country);
        }

        public bool Remove(string countryCode)
        {
            return _dict.TryRemove(countryCode.ToUpperInvariant(), out _);
        }

        public bool TryGet(string countryCode, out BlockedCountry? country)
        {
            return _dict.TryGetValue(countryCode.ToUpperInvariant(), out country);
        }

        public IEnumerable<BlockedCountry> GetAll() => _dict.Values;

        public void AddOrUpdate(BlockedCountry country)
        {
            _dict.AddOrUpdate(
                country.CountryCode.ToUpperInvariant(),
                country,
                (k, v) => country);
        }

        public void RemoveExpiredTemporalBlocks()
        {
            var now = DateTime.UtcNow;
            var expiredKeys = _dict
                .Where(kvp =>
                    kvp.Value.Type == Common.Enums.BlockType.Temporal &&
                    kvp.Value.ExpiresAtUtc.HasValue &&
                    kvp.Value.ExpiresAtUtc.Value <= now)
                .Select(kvp => kvp.Key)
                .ToList();

            foreach (var key in expiredKeys)
            {
                _dict.TryRemove(key, out _);
            }
        }
    
}
}
