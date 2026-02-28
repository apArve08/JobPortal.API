namespace JobPortal.API.Helpers;

/// <summary>
/// Reusable pagination + search query parameters.
/// Controllers bind these from the query string automatically:
///   GET /jobs?page=2&pageSize=10&search=developer&sortBy=createdAt&sortDesc=true
/// </summary>
public class PaginationParams
{
    private const int MaxPageSize = 50;
    private int _pageSize = 10;

    public int Page { get; set; } = 1;

    public int PageSize
    {
        get => _pageSize;
        // Clamp page size so clients cannot request 10,000 rows at once
        set => _pageSize = value > MaxPageSize ? MaxPageSize : value < 1 ? 1 : value;
    }

    public string? Search { get; set; }
    public string? SortBy { get; set; }
    public bool SortDesc { get; set; } = false;
}

/// <summary>
/// Wraps a paginated result set with the metadata the frontend needs to
/// render a pagination control (total pages, current page, etc.)
/// </summary>
public class PagedResult<T>
{
    public IEnumerable<T> Items { get; set; } = Enumerable.Empty<T>();
    public int TotalCount { get; set; }
    public int Page { get; set; }
    public int PageSize { get; set; }
    public int TotalPages => (int)Math.Ceiling((double)TotalCount / PageSize);
    public bool HasNextPage => Page < TotalPages;
    public bool HasPreviousPage => Page > 1;

    public static PagedResult<T> Create(IEnumerable<T> items, int totalCount, int page, int pageSize)
        => new() { Items = items, TotalCount = totalCount, Page = page, PageSize = pageSize };
}
