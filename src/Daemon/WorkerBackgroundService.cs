using Daemon.TaskQueue;
using JetBrains.Annotations;
using Microsoft.Extensions.Options;
using Services.MailRetrievalService;
using Services.Models;

namespace Daemon;

[UsedImplicitly]
public class WorkerBackgroundService(
    IBackgroundTaskQueue taskQueue,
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
            await CheckEmailAsync(stoppingToken);
            await Task.Delay(TimeSpan.FromMinutes(interval), stoppingToken);
        }
    }

    public override async Task StopAsync(CancellationToken cancellationToken)
    {
        if (logger.IsEnabled(LogLevel.Information))
            logger.LogInformation($"{nameof(WorkerBackgroundService)} is stopping.");

        await base.StopAsync(cancellationToken);
    }

    private async Task CheckEmailAsync(CancellationToken stoppingToken)
    {
        if (logger.IsEnabled(LogLevel.Information))
            logger.LogInformation("Checking email at {Time}", DateTimeOffset.Now);

        foreach (var message in await mailRetrievalService.ReadMessagesAsync(stoppingToken))
        {
            await taskQueue.QueueBackgroundWorkItemAsync(ctx => HandleMessageAsync(message, ctx));

            if (logger.IsEnabled(LogLevel.Information))
                logger.LogInformation("Queued {Id} at {Time}", message.InternetMessageId, DateTimeOffset.Now);
        }
    }

    private async ValueTask HandleMessageAsync(MailMessage mailMessage, CancellationToken token)
    {
        try
        {
            // TODO: Parse and send the outgoing message here.

            // Simulate a 5-second task (TODO: Remove this)
            await Task.Delay(TimeSpan.FromSeconds(5), token);

            if (logger.IsEnabled(LogLevel.Information))
                logger.LogInformation("Processed {Id} at {Time}", mailMessage.InternetMessageId, DateTimeOffset.Now);
        }
        catch (OperationCanceledException)
        {
            // Prevent throwing if the Delay is canceled
        }
    }
}
