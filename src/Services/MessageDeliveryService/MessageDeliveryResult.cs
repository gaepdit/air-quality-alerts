namespace Services.MessageDeliveryService;

public record MessageDeliveryResult {
    public int? BulletinId {get;init;}
    public bool IsSuccessful {get;init;}
    public string? ErrorCode {get;init;}
    public List<string> ErrorMessages {get;init;} = new();
    public DateTimeOffset ProcessedAt { get; } = DateTimeOffset.Now;

    public static MessageDeliveryResult Success(int bulletinId) => new() 
    {
        IsSuccessful = true,
        BulletinId = bulletinId,
    };

    public static MessageDeliveryResult Error(string errorCode) => new() 
    {
        IsSuccessful = false,
        ErrorCode = errorCode,
    };

    public static MessageDeliveryResult Error(string errorCode, string errorMessage) => new() 
    {
        IsSuccessful = false,
        ErrorCode = errorCode,
        ErrorMessages = [errorMessage],
    };

    public static MessageDeliveryResult Error(string errorCode, IEnumerable<string> errorMessages) => new() 
    {
        IsSuccessful = false,
        ErrorCode = errorCode,
        ErrorMessages = errorMessages.ToList(),
    };
}