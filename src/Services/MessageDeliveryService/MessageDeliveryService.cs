using JetBrains.Annotations;
using Microsoft.Extensions.Logging;
using System.Text;

namespace Services.MessageDeliveryService;

public interface IMessageDeliveryService
{
    Task<MessageDeliveryResponse> DeliverMessageAsync(OutgoingMessage message, CancellationToken token);
}

public class MessageDeliveryService(IHttpClientFactory http, ILogger<MessageDeliveryService> logger)
    : IMessageDeliveryService
{
    public const string MessageDeliveryHttpClient = nameof(MessageDeliveryHttpClient);
    private const string SendEndpoint = "bulletins/send_now";
    private const string DraftEndpoint = "bulletins.xml";

    public async Task<MessageDeliveryResponse> DeliverMessageAsync(OutgoingMessage message, CancellationToken token)
    {
        var client = http.CreateClient(MessageDeliveryHttpClient);
        var endpoint = message.AsDraft ? DraftEndpoint : SendEndpoint;
        var content = new StringContent(message.AsXmlString(), Encoding.UTF8, "text/xml");

        using var response = await client.PostAsync(endpoint, content, token).ConfigureAwait(false);

        try
        {
            response.EnsureSuccessStatusCode();
        }
        catch (Exception ex)
        {
            return MessageDeliveryResponse.Error(ex.Message, e.GetType().Name);
        }

        var responseMsg = await response.Content.ReadAsStringAsync(token).ConfigureAwait(false);
        var xml = System.Xml.Linq.XElement.Parse(resultContent);
        
        if (xml.Root.Name.ToString() == "bulletin")
        {
            // Return Bulletin ID
            var id = (int)xml.Elements("to-param").SingleOrDefault();
            return MessageDeliveryResponse.Success(id);
        }
        else if (xml.Root.Name.ToString() == "errors")
        {
            // Return error
            var errorCode = (string)xml.Elements("code").FirstOrDefault();
            var errorMessages = xml.Elements("error").Select(el => (string)el);
            return MessageDeliveryResponse.Error(errorCode, errorMessages);
        }

        // Unexpected response
        return MessageDeliveryResponse.Error("", "Unexpected response returned by GovDelivery");
    }
}
