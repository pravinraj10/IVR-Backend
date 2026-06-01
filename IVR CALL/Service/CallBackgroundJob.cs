using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.DependencyInjection;

namespace IVR_CALL.Services
{
    public class CallBackgroundJob : BackgroundService
    {
        private readonly IServiceProvider _serviceProvider;
        private readonly ILogger<CallBackgroundJob> _logger;

        public CallBackgroundJob(IServiceProvider serviceProvider, ILogger<CallBackgroundJob> logger)
        {
            _serviceProvider = serviceProvider;
            _logger = logger;
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            _logger.LogInformation("CallBackgroundJob background service started.");

            while (!stoppingToken.IsCancellationRequested)
            {
                try
                {
                    // WAIT 10 SECONDS BEFORE EACH CHECK
                    await Task.Delay(TimeSpan.FromSeconds(10), stoppingToken);

                    _logger.LogInformation("Checking Pending candidates...");

                    using (var scope = _serviceProvider.CreateScope())
                    {
                        var callService = scope.ServiceProvider
                            .GetRequiredService<CallService>();

                        await callService.StartCalling();
                    }
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex,
                        "An error occurred during CallBackgroundJob execution.");
                }
            }

            _logger.LogInformation("CallBackgroundJob stopped.");
        }
    }
}
