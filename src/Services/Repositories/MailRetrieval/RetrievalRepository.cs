using Microsoft.EntityFrameworkCore;
using Services.Repositories.Context;
using Services.Repositories.Pagination;

namespace Services.Repositories.MailRetrieval;

// Retrieval attempts table

public class RetrievalRepository(IDbContextFactory<AppDbContext> contextFactory) : IRetrievalRepository
{
    public async Task InsertAsync(RetrievalRecord record, CancellationToken token = default)
    {
        var context = await contextFactory.CreateDbContextAsync(token).ConfigureAwait(false);
        await using var contextAsyncDisposable = context.ConfigureAwait(false);

        await context.RetrievalRecords.AddAsync(record, token).ConfigureAwait(false);
        await context.SaveChangesAsync(token).ConfigureAwait(false);
    }

    public async Task<PaginatedResult<RetrievalRecord>> ListAsync(PaginatedRequest paging,
        CancellationToken token = default)
    {
        var context = await contextFactory.CreateDbContextAsync(token).ConfigureAwait(false);
        await using var contextAsyncDisposable = context.ConfigureAwait(false);

        var list = await context.RetrievalRecords.AsNoTracking()
            .OrderByDescending(e => e.AttemptedAt)
            .ThenByDescending(e => e.Id)
            .Skip(paging.Skip)
            .Take(paging.Take)
            .ToListAsync(cancellationToken: token).ConfigureAwait(false);

        var totalCount = await context.RetrievalRecords.CountAsync(token).ConfigureAwait(false);

        return new PaginatedResult<RetrievalRecord>(list, totalCount, paging);
    }
}
