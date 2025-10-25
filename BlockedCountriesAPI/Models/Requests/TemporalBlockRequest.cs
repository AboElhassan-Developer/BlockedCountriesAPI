using System.ComponentModel.DataAnnotations;

namespace BlockedCountriesAPI.Models.Requests
{
    public class TemporalBlockRequest
    {
        [Required(ErrorMessage = "Country code is required")]
        [RegularExpression(@"^[A-Z]{2}$", ErrorMessage = "Country code must be 2 letters (e.g., US, GB, EG)")]
         public string CountryCode { get; set; } = string.Empty;

        [Range(1, 1440, ErrorMessage = "Duration must be between 1 and 1440 minutes")]
        public int DurationMinutes { get; set; }
    }
}