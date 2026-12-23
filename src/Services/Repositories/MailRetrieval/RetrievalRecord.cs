using System.ComponentModel.DataAnnotations;

namespace Services.Repositories.MailRetrieval;

public record RetrievalRecord
{
    private RetrievalRecord() { }

    public Guid Id { get; init; }
    public DateTimeOffset AttemptedAt { get; init; }
    public bool IsSuccess { get; init; }
    public int? CurrentCount { get; init; }
    public long? TotalCount { get; init; }

    [MaxLength(4000)]
    public string? ErrorMessage { get; init; }

    public static RetrievalRecord Success(int currentCount, long? totalCount) => new()
    {
        Id = Guid.NewGuid(),
        IsSuccess = true,
        CurrentCount = currentCount,
        TotalCount = totalCount,
        AttemptedAt = DateTimeOffset.Now,
    };

    public static RetrievalRecord Error(string errorMessage) => new()
    {
        Id = Guid.NewGuid(),
        IsSuccess = false,
        ErrorMessage = errorMessage,
        AttemptedAt = DateTimeOffset.Now,
    };
}
