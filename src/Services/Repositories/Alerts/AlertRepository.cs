using Services.Repositories.Pagination;
using System.Linq.Expressions;

namespace Services.Repositories.Alerts;

// Alert Messages and Alerts tables
public interface IAlertRepository
{
    Task InsertAsync(AlertMessageRecord entity, CancellationToken token = default);

    Task UpdateAsync(AlertMessageRecord entity, CancellationToken token = default);

    Task<AlertMessageRecord?> FindAsync(Expression<Func<AlertMessageRecord, bool>> predicate,
        CancellationToken token = default);

    Task<PaginatedResult<AlertMessageRecord>> ListAsync(PaginatedRequest paging, CancellationToken token = default);

    Task<int> CountAllAsync(CancellationToken token = default);
}

public class AlertRepository : IAlertRepository
{
    public Task InsertAsync(AlertMessageRecord entity, CancellationToken token = default)
    {
        return Task.CompletedTask;
    }

    public Task UpdateAsync(AlertMessageRecord entity, CancellationToken token = default)
    {
        return Task.CompletedTask;
    }

    public Task<AlertMessageRecord?> FindAsync(Expression<Func<AlertMessageRecord, bool>> predicate,
        CancellationToken token = default)
    {
        return Task.FromResult<AlertMessageRecord?>(null);
    }

    public Task<PaginatedResult<AlertMessageRecord>> ListAsync(PaginatedRequest paging,
        CancellationToken token = default)
    {
        return Task.FromResult(new PaginatedResult<AlertMessageRecord>([], 0, new PaginatedRequest(1, 1)));
    }

    public Task<int> CountAllAsync(CancellationToken token = default)
    {
        return Task.FromResult(0);
    }
}
