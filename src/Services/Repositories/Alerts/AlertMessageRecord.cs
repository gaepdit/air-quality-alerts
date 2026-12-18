using Services.MailRetrievalService;
using Services.Utilities;

namespace Services.Repositories.Alerts;

public record AlertMessageRecord
{
    // ReSharper disable once ConvertToPrimaryConstructor
    public AlertMessageRecord(AlertMessage alertMessage)
    {
        Id = Guid.NewGuid();
        InternetMessageId = Guard.NotNullOrWhiteSpace(alertMessage.InternetMessageId);
        AlertMessage = alertMessage;
        RecordCreatedAt = DateTimeOffset.Now;
    }

    public Guid Id { get; init; }
    public bool Processed { get; private set; }
    public string InternetMessageId { get; init; }
    public AlertMessage AlertMessage { get; init; }
    public bool? IsValid { get; private set; }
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
