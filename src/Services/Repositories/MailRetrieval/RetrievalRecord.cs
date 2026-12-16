namespace Services.Repositories.MailRetrieval;

public record RetrievalRecord
{
    private RetrievalRecord() { }

    public DateTimeOffset AttemptedAt { get; init; }
    public bool IsSuccess { get; init; }
    public int? CurrentCount { get; init; }
    public long? TotalCount { get; init; }
    public string? ErrorMessage { get; init; }

    public static RetrievalRecord Success(int currentCount, long? totalCount) => new()
    {
        IsSuccess = true,
        CurrentCount = currentCount,
        TotalCount = totalCount,
        AttemptedAt = DateTimeOffset.Now,
    };

    public static RetrievalRecord Error(string errorMessage) => new()
    {
        IsSuccess = false,
        ErrorMessage = errorMessage,
        AttemptedAt = DateTimeOffset.Now,
    };
}
