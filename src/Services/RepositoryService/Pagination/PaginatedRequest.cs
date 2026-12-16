using Services.Utilities;

namespace Services.RepositoryService.Pagination;

public class PaginatedRequest(int pageNumber, int pageSize)
{
    public int PageSize { get; } = Guard.Positive(pageSize);
    public int PageNumber { get; } = Guard.Positive(pageNumber);

    public int Skip => (PageNumber - 1) * PageSize;
    public int Take => PageSize;
}
