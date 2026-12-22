using Services.Repositories.Pagination;

namespace Services.Repositories.MailRetrieval;

// Retrieval attempts table

public class RetrievalRepository : IRetrievalRepository
{
    public Task InsertAsync(RetrievalRecord record, CancellationToken token = default)
    {
        return Task.CompletedTask;
    }

    public Task<PaginatedResult<RetrievalRecord>> ListAsync(PaginatedRequest paging,
        CancellationToken token = default)
    {
        return Task.FromResult(new PaginatedResult<RetrievalRecord>([], 0, new PaginatedRequest(1, 1)));
    }
}
