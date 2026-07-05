using System.ComponentModel.DataAnnotations;

namespace ProductManagementPanel.Models;

/// <summary>
/// Immutable record of a meaningful action in the system. Written by the
/// AuditService and only ever read (never edited) from the admin UI.
/// </summary>
public class AuditLog
{
    public int Id { get; set; }

    [Required]
    [StringLength(50)]
    public string ActionType { get; set; } = string.Empty;

    [StringLength(100)]
    public string? EntityName { get; set; }

    [StringLength(50)]
    public string? EntityId { get; set; }

    [StringLength(256)]
    public string? UserEmail { get; set; }

    public DateTime Timestamp { get; set; } = DateTime.UtcNow;

    [StringLength(2000)]
    public string? Details { get; set; }
}
