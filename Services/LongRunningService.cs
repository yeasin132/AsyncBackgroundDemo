using Microsoft.Extensions.Logging;

namespace AsyncBackgroundDemo.Services
{
    public class LongRunningService
    {
        private readonly ILogger<LongRunningService> _logger;

        public LongRunningService(ILogger<LongRunningService> logger)
        {
            _logger = logger;
        }

        // ✅ Convert long-running process to async
        public async Task ProcessLargeFileAsync()
        {
            _logger.LogInformation("Started processing large file at {time}", DateTime.Now);

            await Task.Delay(5000); // Simulate time-consuming async work

            _logger.LogInformation("Completed processing large file at {time}", DateTime.Now);
        }
    }
}
