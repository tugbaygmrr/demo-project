using ProductManagementPanel.Models;

namespace ProductManagementPanel.Services;

public interface ITokenService
{
    (string Token, DateTime ExpiresAt) CreateToken(ApplicationUser user, IEnumerable<string> roles);
}
