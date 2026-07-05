using ProductManagementPanel.Models;

namespace ProductManagementPanel.ViewModels;

/// <summary>
/// Carries the current search/filter/sort/paging state to the Index view so
/// links (sort headers, pager, category filter) can preserve the other params.
/// </summary>
public class ProductListViewModel
{
    public PaginatedList<Product> Products { get; set; } = default!;

    // Filter / search state (round-tripped through the query string).
    public string? Search { get; set; }
    public string? Category { get; set; }
    public string SortBy { get; set; } = "createdat";
    public string SortDir { get; set; } = "desc";
    public int PageSize { get; set; } = 8;

    /// <summary>Category names for the filter dropdown, supplied from the database.</summary>
    public IEnumerable<string> Categories { get; set; } = Enumerable.Empty<string>();

    // Helpers used by sortable column headers to toggle direction.
    public string NextDir(string column) =>
        SortBy.Equals(column, StringComparison.OrdinalIgnoreCase) && SortDir == "asc" ? "desc" : "asc";

    public string SortIcon(string column)
    {
        if (!SortBy.Equals(column, StringComparison.OrdinalIgnoreCase)) return "bi-arrow-down-up text-muted";
        return SortDir == "asc" ? "bi-sort-up" : "bi-sort-down";
    }
}
