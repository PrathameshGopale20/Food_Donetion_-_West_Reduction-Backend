using Food_Backend.Interfaces;

namespace Food_Backend.Services
{
    public class ExpiryAlertBackgroundService : BackgroundService
    {
        private readonly IServiceProvider _services;
        private readonly ILogger<ExpiryAlertBackgroundService> _logger;

        public ExpiryAlertBackgroundService(IServiceProvider services, ILogger<ExpiryAlertBackgroundService> logger)
        {
            _services = services;
            _logger = logger;
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            // small delay on startup
            await Task.Delay(TimeSpan.FromSeconds(10), stoppingToken);

            while (!stoppingToken.IsCancellationRequested)
            {
                try
                {
                    using var scope = _services.CreateScope();
                    var notifications = scope.ServiceProvider.GetRequiredService<INotificationService>();
                    await notifications.SendExpiryAlertsAsync();
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Expiry alert background job failed.");
                }

                await Task.Delay(TimeSpan.FromMinutes(5), stoppingToken);
            }
        }
    }
}
