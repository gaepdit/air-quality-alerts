using Microsoft.Extensions.Logging;
using Services.MailParserService;
using Services.MailRetrievalService;
using Services.MessageDeliveryService;
using Services.NotificationService;
using Services.RepositoryService;

namespace Services.MailProcessorService;

public interface IMailProcessorService
{
    ValueTask HandleAlertAsync(AlertMessage message, CancellationToken token);
}

public class MailProcessorService(
    IMailParserService parser,
    IMessageDeliveryService delivery,
    IRepositoryService repository,
    INotificationService notification,
    ILogger<MailProcessorService> logger)
    : IMailProcessorService
{
    public async ValueTask HandleAlertAsync(AlertMessage message, CancellationToken token)
    {
        if (message.Body == null) return;

        // TODO: Check first if outgoing message exists/previously processed (Repository)
        //  If exists as not processed or invalid or successfully delivered, return.
        //  If exists but unsuccessful, retry. (Create as new with RetryCount increment.)
        //  If exists and retry limit exceeded, return. 


        var alertRecord = new MailAlertRecord(message);
        await repository.InsertAlertAsync(alertRecord, token).ConfigureAwait(false);

        var outgoingMessage = parser.ParseMail(message.Body);

        if (outgoingMessage == null)
        {
            alertRecord.IsInvalid();
            await repository.UpdateAlertAsync(alertRecord, token).ConfigureAwait(false);
            return;
        }

        var result = await delivery.DeliverMessageAsync(outgoingMessage, token).ConfigureAwait(false);
        alertRecord.AddDeliveryResult(outgoingMessage, result);
        await repository.UpdateAlertAsync(alertRecord, token).ConfigureAwait(false);

        if (result.IsSuccessful)
        {
            if (logger.IsEnabled(LogLevel.Information))
                logger.LogInformation("Bulletin {BulletinId} created for message {Id} at {Time}",
                    result.BulletinId, message.InternetMessageId, result.ProcessedAt);

            // TODO: Mark the message as read using MS Graph (add a method to IMailRetrievalService)


            return;
        }

        // TODO: Maybe retry?


        await notification.SendAsync(message, outgoingMessage, result, token).ConfigureAwait(false);
        logger.LogError("GovDelivery error {ErrorCode} returned for {Id}.",
            result.ErrorCode, message.InternetMessageId);
    }
}
