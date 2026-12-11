using Azure.Identity;
using JetBrains.Annotations;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Microsoft.Graph;
using Microsoft.Graph.Models;
using Microsoft.Kiota.Abstractions;
using Services.MailProcessorService;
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
    IMailProcessorService processorService,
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
        var messages = await graphClient.Users[_config.MailboxId].MailFolders["Inbox"].Messages.GetAsync(req =>
        {
            req.QueryParameters.Top = 50;
            req.QueryParameters.Select = ["from", "subject", "body", "sentDateTime", "internetMessageId"];
            req.QueryParameters.Filter =
                $"sentDateTime ge {DateTime.Now.AddMinutes(-(_config.EmailCheckFrequency ?? 10L * 2L)):o}";
            AddHeader(req.Headers);
        }, token).ConfigureAwait(false);

        if (messages?.Value == null) return;

        // Iterate over paged messages and queue each for processing
        var pageIterator = PageIterator<Message, MessageCollectionResponse>
            .CreatePageIterator(graphClient, messages, MessageCallback, RequestConfigurator);
        await pageIterator.IterateAsync(token).ConfigureAwait(false);

        return;

        async Task<bool> MessageCallback(Message? message)
        {
            if (message == null) return true;

            await taskQueue.QueueWorkItemAsync(ct => processorService.HandleAlertAsync(new AlertMessage(message), ct))
                .ConfigureAwait(false);

            if (logger.IsEnabled(LogLevel.Information))
                logger.LogInformation("Queued {InternetMessageId}: {Subject}", message.InternetMessageId,
                    message.Subject);

            return true;
        }

        // Used to re-add the header to subsequent requests
        static RequestInformation RequestConfigurator(RequestInformation req)
        {
            AddHeader(req.Headers);
            return req;
        }

        static void AddHeader(RequestHeaders headers) => headers.Add("Prefer", PreferHeader);
    }
}

[UsedImplicitly(ImplicitUseTargetFlags.Members)]
public record GraphMailConfig
{
    public string? TenantId { get; set; }
    public string? ClientId { get; set; }
    public string? ClientSecret { get; set; }
    public string? MailboxId { get; set; }
    public long? EmailCheckFrequency { get; set; }
}
