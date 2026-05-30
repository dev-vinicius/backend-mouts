namespace Ambev.DeveloperEvaluation.Application.Sales.Common;

/// <summary>
/// Generic paged result container for application queries.
/// </summary>
public class PagedResult<T>
{
    public IReadOnlyList<T> Items { get; set; } = [];
    public int CurrentPage { get; set; }
    public int PageSize { get; set; }
    public int TotalCount { get; set; }
    public int TotalPages { get; set; }
}
