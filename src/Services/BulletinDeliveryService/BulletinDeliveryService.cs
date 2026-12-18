using Microsoft.Extensions.Logging;
using System.Text;
using System.Xml.Linq;

namespace Services.BulletinDeliveryService;

public interface IBulletinDeliveryService
{
    Task<BulletinDeliveryResult> DeliverBulletinAsync(Bulletin bulletin, bool asDraft, CancellationToken token);
}

public class BulletinDeliveryService(IHttpClientFactory http, ILogger<BulletinDeliveryService> logger)
    : IBulletinDeliveryService
{
    public const string BulletinDeliveryHttpClient = nameof(BulletinDeliveryHttpClient);
    private const string SendEndpoint = "bulletins/send_now";
    private const string DraftEndpoint = "bulletins.xml";

    public async Task<BulletinDeliveryResult> DeliverBulletinAsync(Bulletin bulletin, bool asDraft,
        CancellationToken token)
    {
        var xmlString = bulletin.AsApiXmlString();
        if (string.IsNullOrWhiteSpace(xmlString))
            return BulletinDeliveryResult.Error("Invalid bulletin format");

        var client = http.CreateClient(BulletinDeliveryHttpClient);
        var endpoint = asDraft ? DraftEndpoint : SendEndpoint;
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
            logger.LogError(ex, "GovDelivery exception for alert {AlertId}.", bulletin.AlertId);
            return BulletinDeliveryResult.Error(ex.GetType().Name, ex.Message);
        }
    }

    internal static BulletinDeliveryResult ReadResponse(string content)
    {
        var xml = XElement.Parse(content);

        switch (xml.Name.LocalName)
        {
            case "bulletin":
            {
                // Return Bulletin ID
                var id = (int)xml.Elements("to-param").Single();
                return BulletinDeliveryResult.Success(id);
            }
            case "errors":
            {
                // Return error
                var errorCode = (string?)xml.Elements("code").FirstOrDefault() ?? string.Empty;
                var errorMessages = xml.Elements("error").Select(el => (string)el);
                return BulletinDeliveryResult.Error(errorCode, errorMessages);
            }
            default:
                // Unexpected response format
                return BulletinDeliveryResult.Error("Unexpected response format returned by GovDelivery");
        }
    }
}
