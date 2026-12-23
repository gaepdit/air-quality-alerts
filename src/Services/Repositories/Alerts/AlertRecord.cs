using JetBrains.Annotations;
using Services.BulletinDeliveryService;
using Services.Utilities;
using System.ComponentModel.DataAnnotations;

namespace Services.Repositories.Alerts;

public record AlertRecord
{
    [UsedImplicitly] // Used by ORM.
    private AlertRecord() { }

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
    public string Alert { get; private init; } = null!;
    public bool IsValid { get; private init; }
    public bool AsDraft { get; private init; }

    // Bulletin
    public Bulletin? Bulletin { get; private init; }
    public int? BulletinId { get; private set; }
    public bool? IsDeliverySuccessful { get; private set; }

    [MaxLength(400)]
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
