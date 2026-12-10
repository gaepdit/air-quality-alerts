using JetBrains.Annotations;

namespace Services.Models;

[UsedImplicitly(ImplicitUseTargetFlags.Members)]
public record Message
{
    public required string From { get; init; }
    public required string Subject { get; init; }
    public required string Body { get; init; }
    public DateTimeOffset SentDateTime { get; init; }
    public required string InternetMessageId { get; init; }
    public required string OutlookImmutableId { get; init; }
}
