using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ProductManagementPanel.Models;
using ProductManagementPanel.Services;

namespace ProductManagementPanel.Controllers;

/// <summary>
/// Audit logs are sensitive, so the whole controller is restricted to Admins.
/// Non-admins hitting this are routed to AccessDenied by the Identity pipeline.
/// </summary>
[Authorize(Roles = Roles.Admin)]
public class AuditLogController : Controller
{
    private readonly IAuditService _audit;

    public AuditLogController(IAuditService audit)
    {
        _audit = audit;
    }

    public async Task<IActionResult> Index(string? actionType, int page = 1)
    {
        var logs = await _audit.GetLogsAsync(actionType, page < 1 ? 1 : page, pageSize: 15);

        ViewBag.ActionTypes = _audit.GetActionTypes();
        ViewBag.SelectedAction = actionType;
        return View(logs);
    }
}
