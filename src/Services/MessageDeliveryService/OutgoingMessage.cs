using JetBrains.Annotations;

namespace Services.MessageDeliveryService;

[UsedImplicitly(ImplicitUseTargetFlags.Members)]
public record OutgoingMessage
{
    public string? TemplateHeader { get; init; }
    public string? Subject { get; init; }
    public string? Body { get; init; }
    public string[] Topics { get; init; } = [];
    public bool AsDraft { get; init; }
    public string? InternetMessageId { get; init; }

    public string AsXmlString()
    {
        if (Body is null || Subject is null || Topics.Length == 0) return string.Empty;

        return "<bulletin></bulletin>";
    }
}
