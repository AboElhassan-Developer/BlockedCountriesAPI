using System.ComponentModel.DataAnnotations;

namespace BlockedCountriesAPI.Models.Requests
{
    public class BlockCountryRequest
    {
        [Required(ErrorMessage = "Country code is required")]
        [RegularExpression(@"^[A-Z]{2}$", ErrorMessage = "Country code must be 2 letters (e.g., US, GB, EG)")]
        public string CountryCode { get; set; } = string.Empty;

        [StringLength(100)]
        public string? CountryName { get; set; }
    }
}
