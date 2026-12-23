using Services.Repositories.Pagination;

namespace Services.Repositories.MailRetrieval;

public interface IRetrievalRepository
{
    Task InsertAsync(RetrievalRecord record, CancellationToken token = default);

    Task<PaginatedResult<RetrievalRecord>> ListAsync(PaginatedRequest paging,
        CancellationToken token = default);
}
