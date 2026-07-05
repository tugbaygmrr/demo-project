namespace ProductManagementPanel.Dtos;

public record LoginRequest(string Email, string Password);

public record AuthResponse(string Token, DateTime ExpiresAt, string Email, IList<string> Roles);

public record ProductDto(
    int Id,
    string Name,
    string? Description,
    decimal Price,
    int StockQuantity,
    string Category,
    DateTime CreatedAt);
