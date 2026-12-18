using Microsoft.Extensions.Logging;
using Services.BulletinDeliveryService;
using Services.MailRetrievalService;
using Services.NotificationService;
using Services.Repositories.Alerts;

namespace Services.MailProcessorService;

public interface IMailProcessorService
{
    ValueTask HandleAlertAsync(AlertMessage message, CancellationToken token);
}

public class MailProcessorService(
    IBulletinDeliveryService delivery,
    IAlertManager alertManager,
    INotificationService notification,
    ILogger<MailProcessorService> logger)
    : IMailProcessorService
{
    public async ValueTask HandleAlertAsync(AlertMessage message, CancellationToken token)
    {
        // TODO: Check first if alert message exists and has been previously processed (Repository)
        //  If so, return.

        var record = await alertManager.CreateAsync(message, token).ConfigureAwait(false);

        foreach (var alert in record.Alerts.Where(a => a.IsValid))
        {
            // Deliver bulletin
            var bulletin = alert.Bulletin!;
            var deliveryResult = await delivery.DeliverBulletinAsync(bulletin, message.AsDraft, token)
                .ConfigureAwait(false);
            alert.AddDeliveryResult(deliveryResult);

            if (deliveryResult.IsSuccessful)
            {
                if (logger.IsEnabled(LogLevel.Information))
                    logger.LogInformation("Bulletin {BulletinId} created for alert {AlertId} at {Time}",
                        deliveryResult.BulletinId, alert.Id, deliveryResult.ProcessedAt);
            }
            else
            {
                await notification.SendAsync(message, alert, deliveryResult, token).ConfigureAwait(false);
                logger.LogError("GovDelivery error {ErrorCode} returned for alert {AlertId}.",
                    deliveryResult.ErrorCode, alert.Id);
            }
        }

        await alertManager.SaveChangesAsync(record, token).ConfigureAwait(false);
    }
}
