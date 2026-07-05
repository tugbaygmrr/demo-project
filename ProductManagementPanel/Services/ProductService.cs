using Microsoft.EntityFrameworkCore;
using ProductManagementPanel.Helpers;
using ProductManagementPanel.Models;
using ProductManagementPanel.Repositories;
using ProductManagementPanel.ViewModels;

namespace ProductManagementPanel.Services;

/// <summary>
/// Owns all product business rules: filtering/sorting/paging, soft-delete,
/// audit stamping and audit-log emission. Controllers stay thin by delegating
/// here (separation of concerns / single responsibility).
/// </summary>
public class ProductService : IProductService
{
    private readonly IRepository<Product> _repository;
    private readonly ICategoryService _categoryService;
    private readonly ICurrentUserService _currentUser;
    private readonly IAuditService _audit;
    private readonly ILogger<ProductService> _logger;

    public ProductService(
        IRepository<Product> repository,
        ICategoryService categoryService,
        ICurrentUserService currentUser,
        IAuditService audit,
        ILogger<ProductService> logger)
    {
        _repository = repository;
        _categoryService = categoryService;
        _currentUser = currentUser;
        _audit = audit;
        _logger = logger;
    }

    // --- Manual mapping (the entity<->form shape is trivial, so a mapping
    //     library isn't worth the dependency). Only editable fields are copied;
    //     audit/soft-delete columns stay server-controlled. ---
    private static ProductFormViewModel ToForm(Product p) => new()
    {
        Id = p.Id,
        Name = p.Name,
        Description = p.Description,
        Price = p.Price,
        StockQuantity = p.StockQuantity,
        Category = p.Category,
        SupplierId = p.SupplierId
    };

    private static void ApplyForm(ProductFormViewModel model, Product product)
    {
        product.Name = model.Name;
        product.Description = model.Description;
        product.Price = model.Price;
        product.StockQuantity = model.StockQuantity;
        product.Category = model.Category;
        product.SupplierId = model.SupplierId;
    }

    public async Task<ProductListViewModel> GetListAsync(ProductQueryOptions options)
    {
        // Soft-deleted rows are already excluded by the global query filter.
        IQueryable<Product> query = _repository.Query().Include(p => p.Supplier);

        if (!string.IsNullOrWhiteSpace(options.Search))
        {
            var term = options.Search.Trim();
            query = query.Where(p =>
                p.Name.Contains(term) ||
                (p.Description != null && p.Description.Contains(term)));
        }

        if (!string.IsNullOrWhiteSpace(options.Category))
            query = query.Where(p => p.Category == options.Category);

        query = ApplySort(query, options.SortBy, options.SortDir);

        var paged = await PaginatedList<Product>.CreateAsync(query, options.Page, options.PageSize);

        return new ProductListViewModel
        {
            Products = paged,
            Search = options.Search,
            Category = options.Category,
            SortBy = options.SortBy,
            SortDir = options.SortDir,
            PageSize = options.PageSize,
            Categories = await _categoryService.GetNamesAsync()
        };
    }

    private static IQueryable<Product> ApplySort(IQueryable<Product> query, string sortBy, string sortDir)
    {
        var desc = sortDir.Equals("desc", StringComparison.OrdinalIgnoreCase);
        return sortBy.ToLowerInvariant() switch
        {
            "name" => desc ? query.OrderByDescending(p => p.Name) : query.OrderBy(p => p.Name),
            "price" => desc ? query.OrderByDescending(p => p.Price) : query.OrderBy(p => p.Price),
            _ => desc ? query.OrderByDescending(p => p.CreatedAt) : query.OrderBy(p => p.CreatedAt),
        };
    }

    public async Task<Product?> GetByIdAsync(int id) =>
        await _repository.Query().Include(p => p.Supplier).FirstOrDefaultAsync(p => p.Id == id);

    public async Task<ProductFormViewModel?> GetForEditAsync(int id)
    {
        var product = await GetByIdAsync(id);
        return product is null ? null : ToForm(product);
    }

    public async Task<Product> CreateAsync(ProductFormViewModel model)
    {
        var product = new Product();
        ApplyForm(model, product);
        product.CreatedAt = DateTime.UtcNow;
        product.CreatedBy = _currentUser.Email;

        await _repository.AddAsync(product);
        await _repository.SaveChangesAsync();

        _logger.LogInformation("Product {Id} created by {User}", product.Id, _currentUser.Email);
        await _audit.LogAsync(AuditActions.ProductCreated, nameof(Product), product.Id.ToString(),
            $"'{product.Name}' oluşturuldu ({product.Category}), fiyat {product.Price.ToTl()}, stok {product.StockQuantity}.");

        return product;
    }

    public async Task<bool> UpdateAsync(ProductFormViewModel model)
    {
        var product = await GetByIdAsync(model.Id);
        if (product is null) return false;

        ApplyForm(model, product);             // copy editable fields onto tracked entity
        product.UpdatedAt = DateTime.UtcNow;
        product.UpdatedBy = _currentUser.Email;

        _repository.Update(product);
        await _repository.SaveChangesAsync();

        _logger.LogInformation("Product {Id} updated by {User}", product.Id, _currentUser.Email);
        await _audit.LogAsync(AuditActions.ProductUpdated, nameof(Product), product.Id.ToString(),
            $"'{product.Name}' güncellendi.");

        return true;
    }

    public async Task<bool> SoftDeleteAsync(int id)
    {
        var product = await GetByIdAsync(id);
        if (product is null) return false;

        // Soft delete: flip the flag instead of removing the row.
        product.IsDeleted = true;
        product.UpdatedAt = DateTime.UtcNow;
        product.UpdatedBy = _currentUser.Email;

        _repository.Update(product);
        await _repository.SaveChangesAsync();

        _logger.LogInformation("Product {Id} soft-deleted by {User}", product.Id, _currentUser.Email);
        await _audit.LogAsync(AuditActions.ProductDeleted, nameof(Product), product.Id.ToString(),
            $"'{product.Name}' silindi.");

        return true;
    }

    public async Task<List<Product>> GetAllForExportAsync(string? search, string? category)
    {
        var query = _repository.Query();

        if (!string.IsNullOrWhiteSpace(search))
        {
            var term = search.Trim();
            query = query.Where(p => p.Name.Contains(term) ||
                (p.Description != null && p.Description.Contains(term)));
        }

        if (!string.IsNullOrWhiteSpace(category))
            query = query.Where(p => p.Category == category);

        return await query.OrderByDescending(p => p.CreatedAt).ToListAsync();
    }

    public async Task<List<Product>> GetLowStockAsync(int threshold) =>
        await _repository.Query()
            .Where(p => p.StockQuantity < threshold)
            .OrderBy(p => p.StockQuantity)
            .ToListAsync();

    public async Task<int> CreateManyAsync(IEnumerable<ProductFormViewModel> models)
    {
        var now = DateTime.UtcNow;
        var products = models.Select(m =>
        {
            var product = new Product();
            ApplyForm(m, product);
            product.CreatedAt = now;
            product.CreatedBy = _currentUser.Email;
            return product;
        }).ToList();

        foreach (var p in products) await _repository.AddAsync(p);
        await _repository.SaveChangesAsync();

        await _audit.LogAsync(AuditActions.ProductCreated, nameof(Product), null,
            $"Excel'den {products.Count} ürün içe aktarıldı.");
        return products.Count;
    }
}
