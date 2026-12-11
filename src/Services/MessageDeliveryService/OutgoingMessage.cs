using JetBrains.Annotations;

namespace Services.MessageDeliveryService;

[UsedImplicitly(ImplicitUseTargetFlags.Members)]
public record OutgoingMessage
{
    public string? TemplateHeader { get; init; }
    public string? Subject { get; init; }
    public string? Body { get; init; }
    public string[] Topics { get; init; } = [];
}
