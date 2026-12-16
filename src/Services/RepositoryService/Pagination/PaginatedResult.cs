using Services.Utilities;

namespace Services.RepositoryService.Pagination;

public class PaginatedResult<T>(IEnumerable<T> items, int totalCount, PaginatedRequest paging)
    where T : class
{
    public IList<T> Items { get; } = (List<T>)[.. items];
    public int TotalCount { get; } = Guard.NotNegative(totalCount);
    public int PageSize { get; } = paging.PageSize;
    public int PageNumber { get; } = paging.PageNumber;

    public int TotalPages => (int)Math.Ceiling(TotalCount / (double)PageSize);
    public int CurrentCount => Items.Count;
    public int FirstItemIndex => Math.Min(PageSize * (PageNumber - 1) + 1, TotalCount);
    public int LastItemIndex => Math.Min(PageSize * PageNumber, TotalCount);
    public bool HasPreviousPage => PageNumber > 1;
    public int PreviousPageNumber => Math.Max(1, PageNumber - 1);
    public bool HasNextPage => PageNumber < TotalPages;
    public int NextPageNumber => Math.Min(PageNumber + 1, TotalPages);
}
