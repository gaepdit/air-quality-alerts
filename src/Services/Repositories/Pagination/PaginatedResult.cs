using Services.Utilities;

namespace Services.Repositories.Pagination;

public interface IPaginatedResult
{
    public int TotalCount { get; }
    public int PageSize { get; }
    public int PageNumber { get; }
    public int TotalPages { get; }
    public int FirstItemIndex { get; }
    public int LastItemIndex { get; }
    public bool HasPreviousPage { get; }
    public int PreviousPageNumber { get; }
    public bool HasNextPage { get; }
    public int NextPageNumber { get; }
}

public class PaginatedResult<T>(IEnumerable<T> items, int totalCount, PaginatedRequest paging) : IPaginatedResult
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
