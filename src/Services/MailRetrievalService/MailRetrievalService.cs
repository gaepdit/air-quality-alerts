using Azure.Identity;
using JetBrains.Annotations;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Microsoft.Graph;
using Microsoft.Graph.Models;
using Microsoft.Kiota.Abstractions;
using Services.Models;

namespace Services.MailRetrievalService;

public interface IMailRetrievalService
{
    public Task<IReadOnlyCollection<MailMessage>> ReadMessagesAsync(CancellationToken token);
}

[UsedImplicitly]
public class MailRetrievalService(IOptions<GraphMailConfig> graphMailOptions, ILogger<MailRetrievalService> logger)
    : IMailRetrievalService
{
    private readonly GraphMailConfig _graph = graphMailOptions.Value;

    public async Task<IReadOnlyCollection<MailMessage>> ReadMessagesAsync(CancellationToken token)
    {
        // Retrieve messages from mailbox
        var credential = new ClientSecretCredential(_graph.TenantId, _graph.ClientId, _graph.ClientSecret);
        var graphClient = new GraphServiceClient(credential);
        var messages = await graphClient.Users[_graph.MailboxId].MailFolders["Inbox"].Messages.GetAsync(conf =>
        {
            conf.QueryParameters.Top = 50;
            conf.QueryParameters.Select = ["from", "subject", "body", "sentDateTime", "internetMessageId"];
            conf.QueryParameters.Filter =
                $"sentDateTime ge {DateTime.Now.AddMinutes(-_graph.EmailCheckFrequency ?? 10 * 2):o}";
            AddRequestHeaders(conf.Headers);
        }, token);

        if (messages?.Value == null) return [];

        var result = new List<MailMessage>();

        // Iterate over paged messages and add each to list
        var pageIterator = PageIterator<Message?, MessageCollectionResponse>
            .CreatePageIterator(graphClient, messages, MessageCallback, RequestConfigurator);
        await pageIterator.IterateAsync(token);

        return result;

        bool MessageCallback(Message? msg)
        {
            if (msg == null) return true;

            if (logger.IsEnabled(LogLevel.Information))
                logger.LogInformation("Received {InternetMessageId}: {Subject}", msg.InternetMessageId, msg.Subject);

            result.Add(new MailMessage(msg));
            return true;
        }

        // Used to configure subsequent page requests
        static RequestInformation RequestConfigurator(RequestInformation req)
        {
            // Re-add the header to subsequent requests
            AddRequestHeaders(req.Headers);
            return req;
        }

        static void AddRequestHeaders(RequestHeaders headers)
        {
            headers.Add("Prefer", """
                                  IdType="ImmutableId", outlook.body-content-type="text"
                                  """);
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
