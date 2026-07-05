using ProductManagementPanel.Models;
using ProductManagementPanel.ViewModels;

namespace ProductManagementPanel.Services;

public interface IAuditService
{
    /// <summary>Writes a single immutable audit entry.</summary>
    Task LogAsync(string actionType, string? entityName = null, string? entityId = null, string? details = null);

    /// <summary>Paged, newest-first audit log for the admin viewer.</summary>
    Task<PaginatedList<AuditLog>> GetLogsAsync(string? actionType, int page, int pageSize);

    IEnumerable<string> GetActionTypes();
}
