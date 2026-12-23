using JetBrains.Annotations;
using Services.MailRetrievalService;
using Services.Utilities;
using System.ComponentModel.DataAnnotations;

namespace Services.Repositories.Alerts;

public class AlertMessageRecord
{
    [UsedImplicitly] // Used by ORM.
    private AlertMessageRecord() { }

    // ReSharper disable once ConvertToPrimaryConstructor
    public AlertMessageRecord(AlertMessage alertMessage)
    {
        Id = Guid.NewGuid();
        RetrievedAt = DateTimeOffset.Now;
        SentAt = alertMessage.SentDateTime;
        InternetMessageId = Guard.NotNullOrWhiteSpace(alertMessage.InternetMessageId);
        AlertMessage = alertMessage;
        RecordCreatedAt = DateTimeOffset.Now;
    }

    public Guid Id { get; init; }
    public DateTimeOffset RetrievedAt { get; private init; }
    public DateTimeOffset? SentAt { get; private init; }
    public bool Processed { get; private set; }

    [MaxLength(400)]
    public string InternetMessageId { get; init; } = null!;

    public AlertMessage AlertMessage { get; init; } = null!;
    public bool? IsValid { get; private set; }

    [MaxLength(4000)]
    public string? InvalidReason { get; private set; }

    // Alerts in message
    public List<AlertRecord> Alerts { get; } = [];

    // Auditing
    public DateTimeOffset RecordCreatedAt { get; init; }
    public DateTimeOffset RecordUpdatedAt { get; private set; }

    public void Invalidate(string? reason)
    {
        Processed = true;
        IsValid = false;
        InvalidReason = reason;
        RecordUpdatedAt = DateTimeOffset.Now;
    }

    public void Validate()
    {
        Processed = true;
        IsValid = true;
        RecordUpdatedAt = DateTimeOffset.Now;
    }
}
