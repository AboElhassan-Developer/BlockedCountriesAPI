using BlockedCountriesAPI.Repositories.Interfaces;

namespace BlockedCountriesAPI.BackgroundServices
{
    public class TemporalBlockCleanupService : BackgroundService
    {
        private readonly ILogger<TemporalBlockCleanupService> _logger;
        private readonly IServiceProvider _serviceProvider;
        private readonly TimeSpan _interval = TimeSpan.FromMinutes(5);

        public TemporalBlockCleanupService(
            ILogger<TemporalBlockCleanupService> logger,
            IServiceProvider serviceProvider)
        {
            _logger = logger;
            _serviceProvider = serviceProvider;
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            _logger.LogInformation("Temporal Block Cleanup Service started.");

            while (!stoppingToken.IsCancellationRequested)
            {
                try
                {
                    using var scope = _serviceProvider.CreateScope();
                    var repository = scope.ServiceProvider
                        .GetRequiredService<IBlockedCountryRepository>();

                    repository.RemoveExpiredTemporalBlocks();
                    _logger.LogInformation("Expired temporal blocks removed at {Time}", DateTime.UtcNow);
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Error in Temporal Block Cleanup Service");
                }

                await Task.Delay(_interval, stoppingToken);
            }
        }
    }
}
