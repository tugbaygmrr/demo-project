namespace ProductManagementPanel.Services;

/// <summary>
/// Abstracts access to the current authenticated user. Injecting this instead
/// of reaching into HttpContext everywhere keeps services testable and free
/// of a hard dependency on the web layer.
/// </summary>
public interface ICurrentUserService
{
    string? Email { get; }
    bool IsAuthenticated { get; }
}
