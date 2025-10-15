using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

namespace AsyncBackgroundDemo.Services
{
    // ✅ Background job that runs every minute
    public class SampleBackgroundJob : BackgroundService
    {
        private readonly ILogger<SampleBackgroundJob> _logger;
        private readonly IServiceProvider _serviceProvider;

        public SampleBackgroundJob(ILogger<SampleBackgroundJob> logger, IServiceProvider serviceProvider)
        {
            _logger = logger;
            _serviceProvider = serviceProvider;
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            _logger.LogInformation("Background job started at: {time}", DateTime.Now);

            while (!stoppingToken.IsCancellationRequested)
            {
                try
                {
                    using (var scope = _serviceProvider.CreateScope())
                    {
                        var longRunningService = scope.ServiceProvider.GetRequiredService<LongRunningService>();
                        await longRunningService.ProcessLargeFileAsync();
                    }

                    _logger.LogInformation("Job executed successfully at {time}", DateTime.Now);
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Error occurred in background job.");
                }

                // Run every minute
                await Task.Delay(TimeSpan.FromMinutes(1), stoppingToken);
            }

            _logger.LogInformation("Background job stopped at: {time}", DateTime.Now);
        }
    }
}
