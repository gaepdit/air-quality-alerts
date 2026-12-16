using Services.RepositoryService.Pagination;
using System.Linq.Expressions;

namespace Services.RepositoryService;

public interface IRepositoryService
{
    Task InsertAsync(MailAlertRecord entity, CancellationToken token = default);

    Task UpdateAsync(MailAlertRecord entity, CancellationToken token = default);

    Task<MailAlertRecord?> FindAsync(Expression<Func<MailAlertRecord, bool>> predicate,
        CancellationToken token = default);

    Task<PaginatedResult<MailAlertRecord>> ListAsync(PaginatedRequest paging, CancellationToken token = default);

    Task<int> CountAllAsync(CancellationToken token = default);
}
