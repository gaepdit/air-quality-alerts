using JetBrains.Annotations;
using Microsoft.Graph.Models;

namespace Services.MailRetrievalService;

[UsedImplicitly(ImplicitUseTargetFlags.Members)]
public record AlertMessage
{
    public AlertMessage(Message message)
    {
        From = message.From?.EmailAddress?.Address;
        Subject = message.Subject;
        Body = message.Body?.Content;
        SentDateTime = message.SentDateTime;
        InternetMessageId = message.InternetMessageId;
        OutlookImmutableId = message.Id;
    }

    public string? From { get; init; }
    public string? Subject { get; init; }
    public string? Body { get; init; }
    public DateTimeOffset? SentDateTime { get; init; }
    public string? InternetMessageId { get; init; }
    public string? OutlookImmutableId { get; init; }
    public DateTimeOffset RetrievedAt { get; } = DateTimeOffset.Now;
}
