using JetBrains.Annotations;
using Microsoft.Extensions.Options;
using Services.MailRetrievalService;

namespace Daemon.HostedServices;

[UsedImplicitly]
public class WorkerBackgroundService(
    IMailRetrievalService mailRetrievalService,
    IOptions<GraphMailConfig> graphMailOptions,
    ILogger<WorkerBackgroundService> logger)
    : BackgroundService
{
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        if (logger.IsEnabled(LogLevel.Information))
            logger.LogInformation($"{nameof(WorkerBackgroundService)} is starting.");

        var interval = graphMailOptions.Value.EmailCheckFrequency ?? 10;

        while (!stoppingToken.IsCancellationRequested)
        {
            await mailRetrievalService.ReadAndQueueMessagesAsync(stoppingToken);
            await Task.Delay(TimeSpan.FromMinutes(interval), stoppingToken);
        }
    }

    public override async Task StopAsync(CancellationToken cancellationToken)
    {
        if (logger.IsEnabled(LogLevel.Information))
            logger.LogInformation($"{nameof(WorkerBackgroundService)} is stopping.");

        await base.StopAsync(cancellationToken);
    }
}
