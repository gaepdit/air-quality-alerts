using Services.Repositories.Pagination;
using System.Linq.Expressions;

namespace Services.Repositories.Alerts;

public interface IAlertRepository
{
    Task InsertAsync(AlertMessageRecord record, CancellationToken token = default);

    Task UpdateAsync(AlertMessageRecord record, CancellationToken token = default);

    Task<AlertMessageRecord?> FindAsync(Expression<Func<AlertMessageRecord, bool>> predicate,
        CancellationToken token = default);

    Task<PaginatedResult<AlertMessageRecord>> ListAsync(PaginatedRequest paging, CancellationToken token = default);

    Task<int> CountAllAsync(CancellationToken token = default);
}
