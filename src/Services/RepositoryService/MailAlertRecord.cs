using Services.MailRetrievalService;
using Services.MessageDeliveryService;
using Services.Utilities;

namespace Services.RepositoryService;

public record MailAlertRecord
{
    // ReSharper disable once ConvertToPrimaryConstructor
    public MailAlertRecord(AlertMessage alertMessage)
    {
        Id = Guid.NewGuid();
        AlertMessageId = Guard.NotNullOrWhiteSpace(alertMessage.InternetMessageId);
        AlertMessageMessage = alertMessage;
        RecordCreatedAt = DateTimeOffset.Now;
    }

    public Guid Id { get; init; }
    public bool Processed { get; private set; }
    public int RetryCount { get; init; }

    // Alert message
    public string AlertMessageId { get; init; }
    public AlertMessage AlertMessageMessage { get; init; }
    public bool? IsValidAlert { get; private set; }

    // Bulletin delivery
    public int? BulletinId { get; private set; } // Add Unique index
    public bool? IsDeliverySuccessful { get; private set; }
    public OutgoingMessage? OutgoingMessage { get; private set; }
    public string? ErrorCode { get; private set; }
    public List<string>? ErrorMessages { get; private set; }

    // Auditing
    public DateTimeOffset RecordCreatedAt { get; init; }
    public DateTimeOffset RecordUpdatedAt { get; private set; }

    public void IsInvalid()
    {
        Processed = true;
        IsValidAlert = false;
    }

    public void AddDeliveryResult(OutgoingMessage outgoingMessage, MessageDeliveryResult deliveryResult)
    {
        Processed = true;
        IsValidAlert = true;
        BulletinId = deliveryResult.BulletinId;
        IsDeliverySuccessful = deliveryResult.IsSuccessful;
        OutgoingMessage = outgoingMessage;
        ErrorCode = deliveryResult.ErrorCode;
        ErrorMessages = deliveryResult.ErrorMessages;
        RecordUpdatedAt = DateTimeOffset.Now;
    }
}
