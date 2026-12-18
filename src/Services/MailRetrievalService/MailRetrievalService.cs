using Azure.Identity;
using JetBrains.Annotations;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Microsoft.Graph;
using Microsoft.Graph.Models;
using Microsoft.Graph.Models.ODataErrors;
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
    private const string PreferHeader = "IdType=\"ImmutableId\", outlook.body-content-type=\"text\"";

    public async Task ReadAndQueueMessagesAsync(CancellationToken token)
    {
        if (logger.IsEnabled(LogLevel.Information))
            logger.LogInformation("Checking email at {Time}", DateTimeOffset.Now);

        // Retrieve messages from mailbox
        var credential = new ClientSecretCredential(_config.TenantId, _config.ClientId, _config.ClientSecret);
        var graphClient = new GraphServiceClient(credential);

        try
        {
            // Retrieve messages from mailbox
            var messages = await graphClient.Users[_config.MailboxId].MailFolders["Inbox"].Messages
                .GetAsync(RequestConfiguration, token).ConfigureAwait(false);

            if (messages?.Value == null)
            {
                await repository.InsertAsync(RetrievalRecord.Error("Null response received"), token)
                    .ConfigureAwait(false);
                return;
            }

            await repository.InsertAsync(RetrievalRecord.Success(messages.Value.Count, messages.OdataCount), token)
                .ConfigureAwait(false);

            // Iterate over pages and process each message
            var pageIterator = PageIterator<Message, MessageCollectionResponse>
                .CreatePageIterator(graphClient, messages, MessageCallback, PageRequestConfigurator);

            await pageIterator.IterateAsync(token).ConfigureAwait(false);
        }
        catch (Exception ex)
        {
            if (ex is ODataError { Error: not null } o)
            {
                logger.LogError(ex, "ODataError {Code} occurred while retrieving emails from MS Graph: {Message}",
                    o.Error.Code, o.Error.Message);
                await repository.InsertAsync(RetrievalRecord.Error($"{o.Error.Code}: {o.Error.Message}"), token)
                    .ConfigureAwait(false);
                await notification.SendAsync(o.Error.Code, o.Error.Message).ConfigureAwait(false);
            }
            else
            {
                logger.LogError(ex, "Exception occurred while retrieving emails from MS Graph");
                await repository.InsertAsync(RetrievalRecord.Error(ex.Message), token).ConfigureAwait(false);
                await notification.SendAsync(ex).ConfigureAwait(false);
            }
        }

        return;

        // == Local functions ==

        // Queue each mail alert for processing
        async Task<bool> MessageCallback(Message? message)
        {
            if (message == null) return true;

            await taskQueue.QueueWorkItemAsync(ct => processor.HandleAlertAsync(new AlertMessage(message), ct))
                .ConfigureAwait(false);

            if (logger.IsEnabled(LogLevel.Information))
                logger.LogInformation("Queued {InternetMessageId}: {Subject}", message.InternetMessageId,
                    message.Subject);

            // Mark message as read
            message.IsRead = true;
            await graphClient.Users[_config.MailboxId].MailFolders["Inbox"].Messages[message.Id]
                .PatchAsync(message, cancellationToken: token).ConfigureAwait(false);

            return true;
        }

        // Configure the MS Graph request
        void RequestConfiguration(
            RequestConfiguration<MessagesRequestBuilder.MessagesRequestBuilderGetQueryParameters> req)
        {
            req.Headers.Add("Prefer", PreferHeader);
            req.QueryParameters.Top = _config.PageSize;
            req.QueryParameters.Count = true;
            req.QueryParameters.Select = ["from", "subject", "body", "sentDateTime", "isRead", "internetMessageId"];

            // Filter for unread messages since the cutoff datetime
            // (Cutoff datetime is based on email check frequency)
            var cutoffDate = DateTime.Now.AddMinutes(-((_config.EmailCheckFrequency ?? 10) * 2));
            req.QueryParameters.Filter = $"isRead eq false and sentDateTime ge {cutoffDate:o}";
        }

        // Configure subsequent MS Graph page requests (used to re-add the "Prefer" header to subsequent requests)
        static RequestInformation PageRequestConfigurator(RequestInformation req)
        {
            req.Headers.Add("Prefer", PreferHeader);
            return req;
        }
    }
}
