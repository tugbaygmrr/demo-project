namespace ProductManagementPanel.ViewModels;

/// <summary>
/// Input parameters for a product listing query. Passing a single options
/// object (instead of six loose args) keeps the service signature stable
/// as we add filters.
/// </summary>
public class ProductQueryOptions
{
    public string? Search { get; set; }
    public string? Category { get; set; }
    public string SortBy { get; set; } = "createdat";
    public string SortDir { get; set; } = "desc";
    public int Page { get; set; } = 1;
    public int PageSize { get; set; } = 8;
}
