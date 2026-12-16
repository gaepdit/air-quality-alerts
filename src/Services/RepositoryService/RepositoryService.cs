using Services.RepositoryService.Pagination;
using System.Linq.Expressions;

namespace Services.RepositoryService;

public interface IRepositoryService
{
    // Alerts table
    Task InsertAlertAsync(MailAlertRecord entity, CancellationToken token = default);

    Task UpdateAlertAsync(MailAlertRecord entity, CancellationToken token = default);

    Task<MailAlertRecord?> FindAlertAsync(Expression<Func<MailAlertRecord, bool>> predicate,
        CancellationToken token = default);

    Task<PaginatedResult<MailAlertRecord>> ListAlertsAsync(PaginatedRequest paging, CancellationToken token = default);

    Task<int> CountAllAlertsAsync(CancellationToken token = default);
}

public class RepositoryService : IRepositoryService
{
    public Task InsertAlertAsync(MailAlertRecord entity, CancellationToken token = default)
    {
        return Task.CompletedTask;
    }

    public Task UpdateAlertAsync(MailAlertRecord entity, CancellationToken token = default)
    {
        return Task.CompletedTask;
    }

    public Task<MailAlertRecord?> FindAlertAsync(Expression<Func<MailAlertRecord, bool>> predicate,
        CancellationToken token = default)
    {
        return Task.FromResult<MailAlertRecord?>(null);
    }

    public Task<PaginatedResult<MailAlertRecord>> ListAlertsAsync(PaginatedRequest paging,
        CancellationToken token = default)
    {
        return Task.FromResult(new PaginatedResult<MailAlertRecord>([], 0, new PaginatedRequest(1, 1)));
    }

    public Task<int> CountAllAlertsAsync(CancellationToken token = default)
    {
        return Task.FromResult(0);
    }
}
