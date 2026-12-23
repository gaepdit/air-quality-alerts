using Services.Repositories.MailRetrieval;
using Services.Repositories.Pagination;

namespace Services.Repositories.DevRepositories;

// Retrieval attempts table

public class DevRetrievalRepository : IRetrievalRepository
{
    private readonly List<RetrievalRecord> _records = CreateSampleRecords();

    public Task InsertAsync(RetrievalRecord record, CancellationToken token = default)
    {
        _records.Add(record);
        return Task.CompletedTask;
    }

    public Task<PaginatedResult<RetrievalRecord>> ListAsync(PaginatedRequest paging,
        CancellationToken token = default)
    {
        var records = _records
            .OrderByDescending(x => x.AttemptedAt)
            .ThenByDescending(x => x.Id)
            .Skip(paging.Skip)
            .Take(paging.Take)
            .ToList();

        return Task.FromResult(new PaginatedResult<RetrievalRecord>(records, _records.Count, paging));
    }

    // Generates sample retrieval records for UI testing.
    private static List<RetrievalRecord> CreateSampleRecords()
    {
        var records = new List<RetrievalRecord>();

        for (var i = 1; i <= 50; i++)
        {
            // Scenario 1: Failed attempt
            if (i % 5 == 0)
            {
                records.Add(RetrievalRecord.Error("No response received"));
                continue;
            }

            // Scenario 2: Successful attempt
            records.Add(RetrievalRecord.Success(i, i * 2));
        }

        return records;
    }
}
