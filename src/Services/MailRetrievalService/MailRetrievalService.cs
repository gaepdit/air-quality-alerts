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
using Services.Queue;
using Services.Repositories.MailRetrieval;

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
    IRetrievalRepository repository,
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

            if (messages?.Value == null)
            {
                await repository.InsertAsync(RetrievalRecord.Error("Null response received"), token)
                    .ConfigureAwait(false);
                return;
            }

            await repository.InsertAsync(RetrievalRecord.Success(messages.Value.Count, messages.OdataCount), token)
                .ConfigureAwait(false);

            // Iterate over pages and queue each message for processing
            var pageIterator = PageIterator<Message, MessageCollectionResponse>
                .CreatePageIterator(graphClient, messages, MessageCallback, PageRequestConfigurator);

            await pageIterator.IterateAsync(token).ConfigureAwait(false);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Exception occurred while retrieving emails from MS Graph");
            await repository.InsertAsync(RetrievalRecord.Error(ex.Message), token).ConfigureAwait(false);
            await notification.SendAsync(ex).ConfigureAwait(false);
        }

        return;

        // == Local functions ==

        // TODO: Filter for unread messages (issue #22)
        // Configure the MS Graph request
        void RequestConfiguration(
            RequestConfiguration<MessagesRequestBuilder.MessagesRequestBuilderGetQueryParameters> req)
        {
            var dateCutoff = DateTime.Now.AddMinutes(-((_config.EmailCheckFrequency ?? 10) * 2));
            req.QueryParameters.Top = _config.PageSize;
            req.QueryParameters.Count = true;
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

            // TODO: Mark the message as read (issue #22)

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
