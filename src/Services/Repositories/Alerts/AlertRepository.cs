using Services.Repositories.Pagination;
using System.Linq.Expressions;

namespace Services.Repositories.Alerts;

// Alerts table
public interface IAlertRepository
{
    Task InsertAlertAsync(AlertRecord entity, CancellationToken token = default);

    Task UpdateAlertAsync(AlertRecord entity, CancellationToken token = default);

    Task<AlertRecord?> FindAlertAsync(Expression<Func<AlertRecord, bool>> predicate,
        CancellationToken token = default);

    Task<PaginatedResult<AlertRecord>> ListAlertsAsync(PaginatedRequest paging, CancellationToken token = default);

    Task<int> CountAllAlertsAsync(CancellationToken token = default);
}

public class AlertRepository : IAlertRepository
{
    public Task InsertAlertAsync(AlertRecord entity, CancellationToken token = default)
    {
        return Task.CompletedTask;
    }

    public Task UpdateAlertAsync(AlertRecord entity, CancellationToken token = default)
    {
        return Task.CompletedTask;
    }

    public Task<AlertRecord?> FindAlertAsync(Expression<Func<AlertRecord, bool>> predicate,
        CancellationToken token = default)
    {
        return Task.FromResult<AlertRecord?>(null);
    }

    public Task<PaginatedResult<AlertRecord>> ListAlertsAsync(PaginatedRequest paging,
        CancellationToken token = default)
    {
        return Task.FromResult(new PaginatedResult<AlertRecord>([], 0, new PaginatedRequest(1, 1)));
    }

    public Task<int> CountAllAlertsAsync(CancellationToken token = default)
    {
        return Task.FromResult(0);
    }
}
