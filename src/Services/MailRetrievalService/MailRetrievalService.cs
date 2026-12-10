using Azure.Identity;
using JetBrains.Annotations;
using Microsoft.Graph;
using Microsoft.Graph.Models;
using Microsoft.Kiota.Abstractions;
using Message = Services.Models.Message;

namespace Services.MailRetrievalService;

public interface IMailRetrievalService
{
    public Task<IReadOnlyCollection<Message>> ReadMessages(MailRetrievalConfig mail, GraphAppConfig graph,
        CancellationToken token);
}

public class MailRetrievalService : IMailRetrievalService
{
    public async Task<IReadOnlyCollection<Message>> ReadMessages(MailRetrievalConfig mail, GraphAppConfig graph,
        CancellationToken token)
    {
        // Retrieve messages from mailbox
        var credential = new ClientSecretCredential(graph.TenantId, graph.ClientId, graph.ClientSecret);
        var client = new GraphServiceClient(credential);
        var messages = await client.Users[mail.Mailbox].Messages.GetAsync(conf =>
        {
            conf.QueryParameters.Top = 999;
            conf.QueryParameters.Select = ["from", "subject", "body", "sentDateTime", "internetMessageId"];
            conf.QueryParameters.Filter = $"sentDateTime ge {mail.CutoffDate!.Value.ToString("o")}";
            AddRequestHeaders(conf.Headers);
        }, token);

        if (messages == null) return [];

        // Iterate over paged messages and add each to list
        var result = new List<Message>();
        var pageIterator = PageIterator<Message, MessageCollectionResponse>
            .CreatePageIterator(client, messages, MessageCallback, RequestConfigurator);
        await pageIterator.IterateAsync(token);
        return result;

        // Callback executed for each item in the collection
        bool MessageCallback(Message msg)
        {
            result.Add(msg);
            Console.WriteLine(msg.Subject);
            return true;
        }

        // Used to configure subsequent page requests
        RequestInformation RequestConfigurator(RequestInformation req)
        {
            // Re-add the header to subsequent requests
            AddRequestHeaders(req.Headers);
            return req;
        }

        void AddRequestHeaders(RequestHeaders headers)
        {
            headers.Add("Prefer", "IdType=\"ImmutableId\"");
            headers.Add("Prefer", "outlook.body-content-type=\"text\"");
        }
    }
}

[UsedImplicitly(ImplicitUseTargetFlags.Members)]
public record MailRetrievalConfig
{
    public string? Mailbox { get; init; }
    public DateOnly? CutoffDate { get; init; }
}

[UsedImplicitly(ImplicitUseTargetFlags.Members)]
public record GraphAppConfig
{
    public string? TenantId { get; init; }
    public string? ClientId { get; init; }
    public string? ClientSecret { get; init; }
}
