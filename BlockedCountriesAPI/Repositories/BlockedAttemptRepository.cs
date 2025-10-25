using BlockedCountriesAPI.Models.Responses;
using BlockedCountriesAPI.Repositories.Interfaces;
using System.Collections.Concurrent;

namespace BlockedCountriesAPI.Repositories
{
    public class BlockedAttemptRepository : IBlockedAttemptRepository
    {
        private readonly ConcurrentBag<BlockedAttemptLog> _bag = new();

        public void Log(BlockedAttemptLog log)
        {
            _bag.Add(log);
        }

        public IEnumerable<BlockedAttemptLog> GetAll() => _bag.ToArray();
    
}
}
