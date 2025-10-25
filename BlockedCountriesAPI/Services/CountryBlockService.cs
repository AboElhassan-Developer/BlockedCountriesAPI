using BlockedCountriesAPI.Models.Entities;
using BlockedCountriesAPI.Models.Requests;
using BlockedCountriesAPI.Models.Responses;
using BlockedCountriesAPI.Repositories.Interfaces;
using BlockedCountriesAPI.Services.Interfaces;

namespace BlockedCountriesAPI.Services
{
    public class CountryBlockService : ICountryBlockService
    {
        private readonly IBlockedCountryRepository _repository;

        public CountryBlockService(IBlockedCountryRepository repository)
        {
            _repository = repository;
        }

        public bool BlockCountry(string countryCode, string countryName = "")
        {
            var country = new BlockedCountry
            {
                CountryCode = countryCode.ToUpper(),
                CountryName = countryName,
                Type = Common.Enums.BlockType.Permanent
            };

            return _repository.Add(country);
        }

        public bool UnblockCountry(string countryCode)
        {
            return _repository.Remove(countryCode);
        }

        public IEnumerable<BlockedCountry> GetBlockedCountries()
        {
            _repository.RemoveExpiredTemporalBlocks();
            return _repository.GetAll();
        }

        public PaginatedResponse<BlockedCountry> GetBlockedCountries(int page, int pageSize, string search = null)
        {
            _repository.RemoveExpiredTemporalBlocks(); 

            var all = _repository.GetAll();

            if (!string.IsNullOrEmpty(search))
            {
                search = search.ToLower();
                all = all.Where(c =>
                    c.CountryCode.ToLower().Contains(search) ||
                    c.CountryName.ToLower().Contains(search));
            }

            //  Order by: Temporal blocks first (with expiry), then permanent
            all = all.OrderByDescending(c => c.Type == Common.Enums.BlockType.Temporal)
                     .ThenBy(c => c.CountryCode);

            var total = all.Count();
            var items = all.Skip((page - 1) * pageSize).Take(pageSize);

            return new PaginatedResponse<BlockedCountry>
            {
                Items = items,
                Page = page,
                PageSize = pageSize,
                Total = total
            };
        }
        public bool IsBlocked(string countryCode)
        {
            _repository.RemoveExpiredTemporalBlocks();
            return _repository.TryGet(countryCode, out _);
        }

        public bool IsCountryBlocked(string countryCode)
        {
            return IsBlocked(countryCode);
        }

        public bool TemporalBlock(string countryCode, int minutes, string countryName = "")
        {
            // Check if country is already blocked
            if (_repository.TryGet(countryCode, out var existing))
            {
                // Country is already blocked (either Temporal or Permanent)
                // Return false to indicate conflict (409)
                return false;
            }

            // Create new temporal block
            var country = new BlockedCountry
            {
                CountryCode = countryCode.ToUpper(),
                CountryName = countryName,
                Type = Common.Enums.BlockType.Temporal,
                ExpiresAtUtc = DateTime.UtcNow.AddMinutes(minutes)
            };

            return _repository.Add(country);
        }

        public void CleanupExpiredTemporal()
        {
            _repository.RemoveExpiredTemporalBlocks();
        }
    }
}
