using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

namespace Services.TaskQueue;

public sealed class QueueBackgroundService(IBackgroundTaskQueue taskQueue, ILogger<QueueBackgroundService> logger)
    : BackgroundService
{
    protected override Task ExecuteAsync(CancellationToken stoppingToken)
    {
        if (logger.IsEnabled(LogLevel.Information))
            logger.LogInformation($"{nameof(QueueBackgroundService)} is starting.");

        return ProcessTaskQueueAsync(stoppingToken);
    }

    public override async Task StopAsync(CancellationToken cancellationToken)
    {
        if (logger.IsEnabled(LogLevel.Information))
            logger.LogInformation($"{nameof(QueueBackgroundService)} is stopping.");

        await base.StopAsync(cancellationToken);
    }

    private async Task ProcessTaskQueueAsync(CancellationToken stoppingToken)
    {
        while (!stoppingToken.IsCancellationRequested)
        {
            try
            {
                var workItem = await taskQueue.DequeueAsync(stoppingToken);
                await workItem(stoppingToken);
            }
            catch (OperationCanceledException)
            {
                // Prevent throwing if stoppingToken was signaled
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Error occurred executing queued task work item.");
            }
        }
    }
}
