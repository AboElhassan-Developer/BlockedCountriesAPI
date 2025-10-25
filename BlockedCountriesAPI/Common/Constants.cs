namespace BlockedCountriesAPI.Common
{
    public static class Constants
    {
        // IP Configuration
        public const string DefaultTestIp = "8.8.8.8";

        // Temporal Block Limits (in minutes)
        public const int MinTemporalMinutes = 1;
        public const int MaxTemporalMinutes = 1440; // 24 hours


        // Pagination Settings
        public const int DefaultPage = 1;
        public const int DefaultPageSize = 10;
        public const int MaxPageSize = 100;
    }
}
