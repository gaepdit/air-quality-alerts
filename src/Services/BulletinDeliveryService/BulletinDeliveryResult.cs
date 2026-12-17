namespace Services.BulletinDeliveryService;

public record BulletinDeliveryResult
{
    public int? BulletinId { get; private init; }
    public bool IsSuccessful { get; private init; }
    public string? ErrorCode { get; private init; }
    public List<string> ErrorMessages { get; private init; } = [];
    public DateTimeOffset ProcessedAt { get; } = DateTimeOffset.Now;

    public static BulletinDeliveryResult Success(int bulletinId) => new()
    {
        IsSuccessful = true,
        BulletinId = bulletinId,
    };

    public static BulletinDeliveryResult Error(string errorMessage) => new()
    {
        IsSuccessful = false,
        ErrorMessages = [errorMessage],
    };

    public static BulletinDeliveryResult Error(string errorCode, string errorMessage) => new()
    {
        IsSuccessful = false,
        ErrorCode = errorCode,
        ErrorMessages = [errorMessage],
    };

    public static BulletinDeliveryResult Error(string errorCode, IEnumerable<string> errorMessages) => new()
    {
        IsSuccessful = false,
        ErrorCode = errorCode,
        ErrorMessages = [.. errorMessages],
    };
}
