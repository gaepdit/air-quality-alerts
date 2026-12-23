using Microsoft.EntityFrameworkCore;
using Services.Repositories.Context;
using Services.Repositories.Pagination;
using System.Linq.Expressions;

namespace Services.Repositories.Alerts;

// Alert Messages and Alerts tables

public sealed class AlertRepository(IDbContextFactory<AppDbContext> contextFactory) : IAlertRepository
{
    public async Task InsertAsync(AlertMessageRecord record, CancellationToken token = default)
    {
        var context = await contextFactory.CreateDbContextAsync(token).ConfigureAwait(false);
        await using var contextAsyncDisposable = context.ConfigureAwait(false);

        await context.AlertMessageRecords.AddAsync(record, token).ConfigureAwait(false);
        await context.SaveChangesAsync(token).ConfigureAwait(false);
    }

    public async Task UpdateAsync(AlertMessageRecord record, CancellationToken token = default)
    {
        var context = await contextFactory.CreateDbContextAsync(token).ConfigureAwait(false);
        await using var contextAsyncDisposable = context.ConfigureAwait(false);

        context.AlertMessageRecords.Update(record);
        await context.SaveChangesAsync(token).ConfigureAwait(false);
    }

    public async Task<AlertMessageRecord?> FindAsync(Expression<Func<AlertMessageRecord, bool>> predicate,
        CancellationToken token = default)
    {
        var context = await contextFactory.CreateDbContextAsync(token).ConfigureAwait(false);
        await using var contextAsyncDisposable = context.ConfigureAwait(false);

        return await context.AlertMessageRecords.AsNoTracking()
            .Include(e => e.Alerts)
            .SingleOrDefaultAsync(predicate, token).ConfigureAwait(false);
    }

    public async Task<PaginatedResult<AlertMessageRecord>> ListAsync(PaginatedRequest paging,
        CancellationToken token = default)
    {
        var context = await contextFactory.CreateDbContextAsync(token).ConfigureAwait(false);
        await using var contextAsyncDisposable = context.ConfigureAwait(false);

        var list = await context.AlertMessageRecords.AsNoTracking()
            .Include(e => e.Alerts)
            .OrderByDescending(e => e.SentAt)
            .ThenByDescending(e => e.Id)
            .Skip(paging.Skip)
            .Take(paging.Take)
            .ToListAsync(cancellationToken: token).ConfigureAwait(false);

        var totalCount = await context.AlertMessageRecords.CountAsync(token).ConfigureAwait(false);

        return new PaginatedResult<AlertMessageRecord>(list, totalCount, paging);
    }
}
