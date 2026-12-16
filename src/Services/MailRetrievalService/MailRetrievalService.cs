using Azure.Identity;
using JetBrains.Annotations;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Microsoft.Graph;
using Microsoft.Graph.Models;
using Microsoft.Graph.Users.Item.MailFolders.Item.Messages;
using Microsoft.Kiota.Abstractions;
using Services.MailProcessorService;
using Services.NotificationService;
using Services.TaskQueue;

namespace Services.MailRetrievalService;

public interface IMailRetrievalService
{
    Task ReadAndQueueMessagesAsync(CancellationToken token);
}

[UsedImplicitly]
public class MailRetrievalService(
    IBackgroundTaskQueue taskQueue,
    IOptions<GraphMailConfig> graphMailOptions,
    IMailProcessorService processor,
    INotificationService notification,
    ILogger<MailRetrievalService> logger)
    : IMailRetrievalService
{
    private readonly GraphMailConfig _config = graphMailOptions.Value;

    public async Task ReadAndQueueMessagesAsync(CancellationToken token)
    {
        if (logger.IsEnabled(LogLevel.Information))
            logger.LogInformation("Checking email at {Time}", DateTimeOffset.Now);

        // Retrieve messages from mailbox
        var credential = new ClientSecretCredential(_config.TenantId, _config.ClientId, _config.ClientSecret);
        var graphClient = new GraphServiceClient(credential);

        try
        {
            var messages = await graphClient.Users[_config.MailboxId].MailFolders["Inbox"]
                .Messages.GetAsync(RequestConfiguration, token).ConfigureAwait(false);

            if (messages?.Value == null) return;

            // Iterate over paged messages and queue each for processing
            var pageIterator = PageIterator<Message, MessageCollectionResponse>
                .CreatePageIterator(graphClient, messages, MessageCallback, PageRequestConfigurator);
            await pageIterator.IterateAsync(token).ConfigureAwait(false);
        }
        catch (Exception ex)
        {
            await notification.SendAsync(ex).ConfigureAwait(false);
            logger.LogError(ex, "Exception occurred while retrieving emails from MS Graph");
        }

        return;

        // == Local functions ==

        // Configure the MS Graph request
        void RequestConfiguration(
            RequestConfiguration<MessagesRequestBuilder.MessagesRequestBuilderGetQueryParameters> req)
        {
            var dateCutoff = DateTime.Now.AddMinutes(-((_config.EmailCheckFrequency ?? 10) * 2));
            req.QueryParameters.Top = 50;
            req.QueryParameters.Select = ["from", "subject", "body", "sentDateTime", "internetMessageId"];
            req.QueryParameters.Filter = $"sentDateTime ge {dateCutoff:o}";
            AddRequestHeader(req.Headers);
        }

        // Queue each mail alert for processing
        async Task<bool> MessageCallback(Message? message)
        {
            if (message == null) return true;

            await taskQueue.QueueWorkItemAsync(ct => processor.HandleAlertAsync(new AlertMessage(message), ct))
                .ConfigureAwait(false);

            if (logger.IsEnabled(LogLevel.Information))
                logger.LogInformation("Queued {InternetMessageId}: {Subject}", message.InternetMessageId,
                    message.Subject);

            return true;
        }

        // Configure subsequent MS Graph page requests (used to re-add the header to subsequent requests)
        static RequestInformation PageRequestConfigurator(RequestInformation req)
        {
            AddRequestHeader(req.Headers);
            return req;
        }

        static void AddRequestHeader(RequestHeaders headers) =>
            headers.Add("Prefer", "IdType=\"ImmutableId\", outlook.body-content-type=\"text\"");
    }
}
