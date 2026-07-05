using ProductManagementPanel.ViewModels;

namespace ProductManagementPanel.Services;

public interface IDashboardService
{
    Task<DashboardViewModel> GetDashboardAsync();
}
