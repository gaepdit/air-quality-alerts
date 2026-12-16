using Services.Repositories.Pagination;

namespace Services.Repositories.MailRetrieval;

public interface IRetrievalRepository
{
    // Retrieval attempts table
    Task SaveAttemptAsync(RetrievalRecord record, CancellationToken token = default);

    Task<PaginatedResult<RetrievalRecord>> ListRetrievalAttemptsAsync(PaginatedRequest paging,
        CancellationToken token = default);
}

public class RetrievalRepository : IRetrievalRepository
{
    public Task SaveAttemptAsync(RetrievalRecord record, CancellationToken token = default)
    {
        return Task.CompletedTask;
    }

    public Task<PaginatedResult<RetrievalRecord>> ListRetrievalAttemptsAsync(PaginatedRequest paging,
        CancellationToken token = default)
    {
        return Task.FromResult(new PaginatedResult<RetrievalRecord>([], 0, new PaginatedRequest(1, 1)));
    }
}
