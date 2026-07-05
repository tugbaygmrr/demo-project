using ProductManagementPanel.Models;
using ProductManagementPanel.Repositories;
using ProductManagementPanel.ViewModels;

namespace ProductManagementPanel.Services;

/// <inheritdoc />
public class AuditService : IAuditService
{
    private readonly IRepository<AuditLog> _repository;
    private readonly ICurrentUserService _currentUser;
    private readonly ILogger<AuditService> _logger;

    public AuditService(
        IRepository<AuditLog> repository,
        ICurrentUserService currentUser,
        ILogger<AuditService> logger)
    {
        _repository = repository;
        _currentUser = currentUser;
        _logger = logger;
    }

    public async Task LogAsync(string actionType, string? entityName = null, string? entityId = null, string? details = null)
    {
        // Auditing must never break the primary operation, so failures here
        // are logged and swallowed rather than propagated.
        try
        {
            var entry = new AuditLog
            {
                ActionType = actionType,
                EntityName = entityName,
                EntityId = entityId,
                UserEmail = _currentUser.Email ?? "system",
                Details = details,
                Timestamp = DateTime.UtcNow
            };

            await _repository.AddAsync(entry);
            await _repository.SaveChangesAsync();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to write audit log for action {ActionType}", actionType);
        }
    }

    public async Task<PaginatedList<AuditLog>> GetLogsAsync(string? actionType, int page, int pageSize)
    {
        var query = _repository.Query();

        if (!string.IsNullOrWhiteSpace(actionType))
            query = query.Where(a => a.ActionType == actionType);

        query = query.OrderByDescending(a => a.Timestamp);

        return await PaginatedList<AuditLog>.CreateAsync(query, page, pageSize);
    }

    public IEnumerable<string> GetActionTypes() => new[]
    {
        AuditActions.ProductCreated,
        AuditActions.ProductUpdated,
        AuditActions.ProductDeleted,
        AuditActions.CategoryCreated,
        AuditActions.CategoryUpdated,
        AuditActions.CategoryDeleted,
        AuditActions.UserUpdated,
        AuditActions.UserDeleted,
        AuditActions.StockIn,
        AuditActions.StockOut,
        AuditActions.SupplierCreated,
        AuditActions.SupplierUpdated,
        AuditActions.SupplierDeleted,
        AuditActions.UserLogin,
        AuditActions.UserLogout
    };
}
