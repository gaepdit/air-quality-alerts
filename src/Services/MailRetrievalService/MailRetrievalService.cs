using Azure.Identity;
using JetBrains.Annotations;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Microsoft.Graph;
using Microsoft.Graph.Models;
using Microsoft.Kiota.Abstractions;
using Services.MailParserService;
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
    ILogger<MailRetrievalService> logger)
    : IMailRetrievalService
{
    private readonly GraphMailConfig _graph = graphMailOptions.Value;
    private const string PreferHeader = "IdType=\"ImmutableId\", outlook.body-content-type=\"text\"";

    public async Task ReadAndQueueMessagesAsync(CancellationToken token)
    {
        if (logger.IsEnabled(LogLevel.Information))
            logger.LogInformation("Checking email at {Time}", DateTimeOffset.Now);

        // Retrieve messages from mailbox
        var credential = new ClientSecretCredential(_graph.TenantId, _graph.ClientId, _graph.ClientSecret);
        var graphClient = new GraphServiceClient(credential);
        var messages = await graphClient.Users[_graph.MailboxId].MailFolders["Inbox"].Messages.GetAsync(req =>
        {
            req.QueryParameters.Top = 50;
            req.QueryParameters.Select = ["from", "subject", "body", "sentDateTime", "internetMessageId"];
            req.QueryParameters.Filter =
                $"sentDateTime ge {DateTime.Now.AddMinutes(-_graph.EmailCheckFrequency ?? 10 * 2):o}";
            AddHeader(req.Headers);
        }, token);

        if (messages?.Value == null) return;

        // Iterate over paged messages and queue each for processing
        var pageIterator = PageIterator<Message, MessageCollectionResponse>
            .CreatePageIterator(graphClient, messages, MessageCallback, RequestConfigurator);
        await pageIterator.IterateAsync(token);

        return;

        async Task<bool> MessageCallback(Message? message)
        {
            if (message == null) return true;

            await taskQueue.QueueWorkItemAsync(ctx => HandleMessageAsync(new AlertMessage(message), ctx));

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

    private async ValueTask HandleMessageAsync(AlertMessage alertMessage, CancellationToken token)
    {
        try
        {
            // TODO: Parse and send the outgoing message here.
            //       For now, simulate a 5-second task (remove this later).
            await Task.Delay(TimeSpan.FromSeconds(5), token);

            if (logger.IsEnabled(LogLevel.Information))
                logger.LogInformation("Processed {Id} at {Time}", alertMessage.InternetMessageId, DateTimeOffset.Now);
        }
        catch (OperationCanceledException)
        {
            // Prevent throwing if the Delay is canceled
        }
    }
}

[UsedImplicitly(ImplicitUseTargetFlags.Members)]
public record GraphMailConfig
{
    public string? TenantId { get; set; }
    public string? ClientId { get; set; }
    public string? ClientSecret { get; set; }
    public string? MailboxId { get; set; }
    public int? EmailCheckFrequency { get; set; }
}
