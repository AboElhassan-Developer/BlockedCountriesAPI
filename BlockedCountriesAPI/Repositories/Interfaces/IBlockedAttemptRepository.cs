using BlockedCountriesAPI.Models.Responses;

namespace BlockedCountriesAPI.Repositories.Interfaces
{
    public interface IBlockedAttemptRepository
    {
        void Log(BlockedAttemptLog log);
        IEnumerable<BlockedAttemptLog> GetAll();
    }
}
