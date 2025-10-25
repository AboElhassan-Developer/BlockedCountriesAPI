using BlockedCountriesAPI.Models.Responses;
using BlockedCountriesAPI.Repositories.Interfaces;
using BlockedCountriesAPI.Services.Interfaces;

namespace BlockedCountriesAPI.Services
{
    public class BlockedAttemptLogger : IBlockedAttemptLogger
    {
        private readonly IBlockedAttemptRepository _repository;

        public BlockedAttemptLogger(IBlockedAttemptRepository repository)
        {
            _repository = repository;
        }

        public void LogAttempt(BlockedAttemptLog log)
        {
            log.TimestampUtc = DateTime.UtcNow;
            _repository.Log(log);
        }

        public IEnumerable<BlockedAttemptLog> GetAll()
        {
            return _repository.GetAll().OrderByDescending(a => a.TimestampUtc);
        }

        public PaginatedResponse<BlockedAttemptLog> GetBlockedAttempts(int page, int pageSize)
        {
            var all = _repository.GetAll().OrderByDescending(a => a.TimestampUtc);
            var total = all.Count();
            var items = all.Skip((page - 1) * pageSize).Take(pageSize);

            return new PaginatedResponse<BlockedAttemptLog>
            {
                Items = items,
                Page = page,
                PageSize = pageSize,
                Total = total
            };
        }
    }
}
