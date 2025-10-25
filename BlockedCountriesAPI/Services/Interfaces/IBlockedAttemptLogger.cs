using BlockedCountriesAPI.Models.Responses;

namespace BlockedCountriesAPI.Services.Interfaces
{
    public interface IBlockedAttemptLogger
    {
        void LogAttempt(BlockedAttemptLog log);
        IEnumerable<BlockedAttemptLog> GetAll();
        PaginatedResponse<BlockedAttemptLog> GetBlockedAttempts(int page, int pageSize);
    }
}
