using Microsoft.Extensions.Logging;
using System.Text;
using System.Xml.Linq;

namespace Services.MessageDeliveryService;

public interface IMessageDeliveryService
{
    Task<MessageDeliveryResult> DeliverMessageAsync(OutgoingMessage message, CancellationToken token);
}

public class MessageDeliveryService(IHttpClientFactory http, ILogger<MessageDeliveryService> logger)
    : IMessageDeliveryService
{
    public const string MessageDeliveryHttpClient = nameof(MessageDeliveryHttpClient);
    private const string SendEndpoint = "bulletins/send_now";
    private const string DraftEndpoint = "bulletins.xml";

    public async Task<MessageDeliveryResult> DeliverMessageAsync(OutgoingMessage message, CancellationToken token)
    {
        var xmlString = message.AsXmlString();
        if (string.IsNullOrWhiteSpace(xmlString))
            return MessageDeliveryResult.Error("", "Invalid outgoing message format");

        var client = http.CreateClient(MessageDeliveryHttpClient);
        var endpoint = message.AsDraft ? DraftEndpoint : SendEndpoint;
        var content = new StringContent(xmlString, Encoding.UTF8, "text/xml");

        using var response = await client.PostAsync(endpoint, content, token).ConfigureAwait(false);

        try
        {
            response.EnsureSuccessStatusCode();
            var resultContent = await response.Content.ReadAsStringAsync(token).ConfigureAwait(false);
            return ReadResponse(resultContent);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "GovDelivery exception for message {Id}.", message.InternetMessageId);
            return MessageDeliveryResult.Error(ex.Message, ex.GetType().Name);
        }
    }

    internal static MessageDeliveryResult ReadResponse(string content)
    {
        var xml = XElement.Parse(content);

        switch (xml.Name.LocalName)
        {
            case "bulletin":
            {
                // Return Bulletin ID
                var id = (int)xml.Elements("to-param").Single();
                return MessageDeliveryResult.Success(id);
            }
            case "errors":
            {
                // Return error
                var errorCode = (string?)xml.Elements("code").FirstOrDefault() ?? string.Empty;
                var errorMessages = xml.Elements("error").Select(el => (string)el);
                return MessageDeliveryResult.Error(errorCode, errorMessages);
            }
            default:
                // Unexpected response format
                return MessageDeliveryResult.Error("", "Unexpected response format returned by GovDelivery");
        }
    }
}
