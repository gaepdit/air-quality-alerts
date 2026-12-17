using Services.BulletinDeliveryService;
using Services.Utilities;

namespace Services.Repositories.Alerts;

public record AlertRecord
{
    public AlertRecord(string alert, Bulletin? bulletin, bool asDraft)
    {
        Id = Guid.NewGuid();
        Alert = Guard.NotNullOrWhiteSpace(alert);
        AsDraft = asDraft;
        RecordCreatedAt = DateTimeOffset.Now;

        if (bulletin is null) return;
        IsValid = true;
        Bulletin = bulletin;
        Bulletin.AlertId = Id;
    }

    public Guid Id { get; private init; }
    public string Alert { get; private init; }
    public bool IsValid { get; private init; }
    public bool AsDraft { get; private init; }

    // Bulletin
    public Bulletin? Bulletin { get; set; }
    public int? BulletinId { get; private set; } // Add Unique index
    public bool? IsDeliverySuccessful { get; private set; }
    public string? ErrorCode { get; private set; }
    public List<string>? ErrorMessages { get; private set; }

    // Auditing
    public DateTimeOffset RecordCreatedAt { get; init; }
    public DateTimeOffset RecordUpdatedAt { get; private set; }

    public void AddDeliveryResult(BulletinDeliveryResult deliveryResult)
    {
        BulletinId = deliveryResult.BulletinId;
        IsDeliverySuccessful = deliveryResult.IsSuccessful;
        ErrorCode = deliveryResult.ErrorCode;
        ErrorMessages = deliveryResult.ErrorMessages;
        RecordUpdatedAt = DateTimeOffset.Now;
    }
}
