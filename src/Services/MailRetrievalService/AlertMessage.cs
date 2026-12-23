using JetBrains.Annotations;
using Microsoft.Graph.Models;

namespace Services.MailRetrievalService;

[UsedImplicitly(ImplicitUseTargetFlags.Members)]
public record AlertMessage
{
    [UsedImplicitly] // Used by ORM.
    private AlertMessage() { }

    public AlertMessage(Message message)
    {
        From = message.From?.EmailAddress?.Address;
        Subject = message.Subject;
        Body = message.Body?.Content;
        SentDateTime = message.SentDateTime;
        InternetMessageId = message.InternetMessageId;
        OutlookImmutableId = message.Id;
        RetrievedAt = DateTimeOffset.Now;
        AsDraft = message.Subject?.StartsWith("TEST") ?? true;
    }

    public string? From { get; private init; }
    public string? Subject { get; private init; }
    public string? Body { get; private init; }
    public DateTimeOffset? SentDateTime { get; private init; }
    public string? InternetMessageId { get; private init; }
    public string? OutlookImmutableId { get; private init; }
    public DateTimeOffset RetrievedAt { get; }
    public bool AsDraft { get; private init; }
}
