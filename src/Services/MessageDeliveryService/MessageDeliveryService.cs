using JetBrains.Annotations;
using Microsoft.Extensions.Logging;
using System.Text;

namespace Services.MessageDeliveryService;

public interface IMessageDeliveryService
{
    Task<bool> DeliverMessageAsync(OutgoingMessage message, CancellationToken token);
}

public class MessageDeliveryService(IHttpClientFactory http, ILogger<MessageDeliveryService> logger)
    : IMessageDeliveryService
{
    public const string MessageDeliveryHttpClient = nameof(MessageDeliveryHttpClient);
    private const string SendEndpoint = "bulletins/send_now";
    private const string DraftEndpoint = "bulletins.xml";
    private const string ListDraftsEndpoint = "bulletins/draft.xml";

    public async Task<bool> DeliverMessageAsync(OutgoingMessage message, CancellationToken token)
    {
        var client = http.CreateClient(MessageDeliveryHttpClient);
        var endpoint = message.AsDraft ? DraftEndpoint : SendEndpoint;
        var content = new StringContent(message.AsXmlString(), Encoding.UTF8, "text/xml");

        // using var response = await client.PostAsync(endpoint, content, token).ConfigureAwait(false);
        using var response = await client.GetAsync(ListDraftsEndpoint, token).ConfigureAwait(false);

        try
        {
            response.EnsureSuccessStatusCode();
        }
        catch (Exception ex)
        {
            // TODO: Notify admins (NotificationService)
            logger.LogError(ex, "Error occurred processing {Id}.", message.InternetMessageId);
            return true;
        }

        // TODO: interpret the response
        var responseMsg = await response.Content.ReadAsStringAsync(token).ConfigureAwait(false);

        return true;
    }
}

[UsedImplicitly(ImplicitUseTargetFlags.Members)]
public record GovDeliveryConfig
{
    public string? HostAddress { get; set; }
    public string? AccountCode { get; set; }
    public string? BasicAuth { get; set; }
}
