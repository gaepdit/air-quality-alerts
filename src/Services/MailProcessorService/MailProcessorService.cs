using Microsoft.Extensions.Logging;
using Services.MailParserService;
using Services.MailRetrievalService;
using Services.MessageDeliveryService;

namespace Services.MailProcessorService;

public interface IMailProcessorService
{
    ValueTask HandleAlertAsync(AlertMessage alertMessage, CancellationToken token);
}

public class MailProcessorService(
    IMailParserService parserService,
    IMessageDeliveryService deliveryService,
    ILogger<MailProcessorService> logger)
    : IMailProcessorService
{
    public async ValueTask HandleAlertAsync(AlertMessage alertMessage, CancellationToken token)
    {
        try
        {
            if (alertMessage.Body == null) return;

            // TODO: Check if outgoing message has already been sent for this alert (Repository)

            var outgoingMessage = parserService.ParseMail(alertMessage.Body);
            var result = await deliveryService.DeliverMessageAsync(outgoingMessage, token).ConfigureAwait(false);

            // TODO: Handle result errors and notify admins (NotificationService)
            //      Maybe retry?

            // TODO: Mark the message as read using MS Graph (add a method to IMailRetrievalService)

            // TODO: Save results in DB (Repository)

            if (logger.IsEnabled(LogLevel.Information))
                logger.LogInformation("Processed {Id} at {Time}", alertMessage.InternetMessageId, DateTimeOffset.Now);
        }
        catch (Exception ex)
        {
            // TODO: Notify admins (NotificationService)
            logger.LogError(ex, "Error occurred processing {Id}.", alertMessage.InternetMessageId);
        }
    }
}
