
using BlockedCountriesAPI.Models.Responses;

namespace BlockedCountriesAPI.Services.Interfaces
{
    public interface IGeolocationService
    {
        Task<IpLookupResponse> LookupIpAsync(string ip);
    }
}
