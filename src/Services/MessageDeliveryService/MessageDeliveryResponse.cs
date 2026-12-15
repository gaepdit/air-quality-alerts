namespace Services.MessageDeliveryService;

public record MessageDeliveryResponse {
    public int? BulletinId {get;init;}
    public bool IsSuccessful {get;init;}
    public string? ErrorCode {get;init;}
    public List<string> ErrorMessages {get;init;} = new();
    public DateTimeOffset ProcessedAt { get; } = DateTimeOffset.Now();

    public static MessageDeliveryResponse Success(int bulletinId) => new() 
    {
        IsSuccessful = true,
        BulletinId = bulletinId,
    };

    public static MessageDeliveryResponse Error(string errorCode, string? errorMessage = null) => new() 
    {
        IsSuccessful = false,
        ErrorCode = errorCode,
        if(errorMessage != null) ErrorMessages.Add(errorMessage),
    };

    public static MessageDeliveryResponse Error(string errorCode, IEnumerable<string> errorMessages) => new() 
    {
        IsSuccessful = false,
        ErrorCode = errorCode,
        ErrorMessages.AddRange(errorMessages),
    };
}