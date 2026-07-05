using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging.Abstractions;
using Moq;
using ProductManagementPanel.Data;
using ProductManagementPanel.Models;
using ProductManagementPanel.Services;
using ProductManagementPanel.ViewModels;
using Xunit;

namespace ProductManagementPanel.Tests;

public class ProductServiceTests
{
    private static ProductService Build(ApplicationDbContext ctx, string email = "tester@example.com")
    {
        var category = new Mock<ICategoryService>();
        category.Setup(c => c.GetNamesAsync()).ReturnsAsync(new List<string>());
        return new ProductService(
            TestFactory.Repo<Product>(ctx),
            category.Object,
            TestFactory.CurrentUser(email).Object,
            TestFactory.Audit().Object,
            NullLogger<ProductService>.Instance);
    }

    private static ProductFormViewModel Form(string name = "Test Ürün", string category = "Elektronik", decimal price = 10m, int stock = 5) =>
        new() { Name = name, Category = category, Price = price, StockQuantity = stock, Description = "d" };

    [Fact]
    public async Task CreateAsync_persists_product_and_stamps_creator()
    {
        using var ctx = TestFactory.NewContext();
        var service = Build(ctx, "creator@example.com");

        var created = await service.CreateAsync(Form(name: "Mouse"));

        var saved = await ctx.Products.FindAsync(created.Id);
        Assert.NotNull(saved);
        Assert.Equal("Mouse", saved!.Name);
        Assert.Equal("creator@example.com", saved.CreatedBy);
        Assert.False(saved.IsDeleted);
        Assert.True(saved.CreatedAt <= DateTime.UtcNow);
    }

    [Fact]
    public async Task SoftDeleteAsync_flags_deleted_and_hides_from_listing()
    {
        using var ctx = TestFactory.NewContext();
        var service = Build(ctx);
        var created = await service.CreateAsync(Form(name: "Silinecek"));

        var ok = await service.SoftDeleteAsync(created.Id);

        Assert.True(ok);
        // Global query filter must exclude it from normal reads...
        var list = await service.GetListAsync(new ProductQueryOptions());
        Assert.DoesNotContain(list.Products.Items, p => p.Id == created.Id);
        // ...but the row still exists (soft delete, not physical).
        var raw = ctx.Products.IgnoreQueryFilters().Single(p => p.Id == created.Id);
        Assert.True(raw.IsDeleted);
    }

    [Fact]
    public async Task SoftDeleteAsync_returns_false_when_missing()
    {
        using var ctx = TestFactory.NewContext();
        var service = Build(ctx);
        Assert.False(await service.SoftDeleteAsync(999));
    }

    [Fact]
    public async Task GetListAsync_filters_by_category_and_search()
    {
        using var ctx = TestFactory.NewContext();
        var service = Build(ctx);
        await service.CreateAsync(Form(name: "CNC Tezgah", category: "CNC"));
        await service.CreateAsync(Form(name: "Kaynak Makinesi", category: "Kaynak"));

        var byCategory = await service.GetListAsync(new ProductQueryOptions { Category = "CNC" });
        Assert.Single(byCategory.Products.Items);
        Assert.Equal("CNC Tezgah", byCategory.Products.Items[0].Name);

        var bySearch = await service.GetListAsync(new ProductQueryOptions { Search = "Kaynak" });
        Assert.Single(bySearch.Products.Items);
    }

    [Fact]
    public async Task GetListAsync_sorts_by_price_descending()
    {
        using var ctx = TestFactory.NewContext();
        var service = Build(ctx);
        await service.CreateAsync(Form(name: "Ucuz", price: 10m));
        await service.CreateAsync(Form(name: "Pahalı", price: 1000m));

        var result = await service.GetListAsync(new ProductQueryOptions { SortBy = "price", SortDir = "desc" });

        Assert.Equal("Pahalı", result.Products.Items.First().Name);
    }

    [Fact]
    public async Task UpdateAsync_changes_editable_fields_and_stamps_updater()
    {
        using var ctx = TestFactory.NewContext();
        var service = Build(ctx, "editor@example.com");
        var created = await service.CreateAsync(Form(name: "Eski", price: 5m));

        var ok = await service.UpdateAsync(new ProductFormViewModel
        {
            Id = created.Id,
            Name = "Yeni",
            Category = created.Category,
            Price = 42m,
            StockQuantity = 3
        });

        Assert.True(ok);
        var saved = await ctx.Products.FindAsync(created.Id);
        Assert.Equal("Yeni", saved!.Name);
        Assert.Equal(42m, saved.Price);
        Assert.Equal("editor@example.com", saved.UpdatedBy);
        Assert.NotNull(saved.UpdatedAt);
    }

    [Fact]
    public async Task UpdateAsync_returns_false_when_missing()
    {
        using var ctx = TestFactory.NewContext();
        var service = Build(ctx);
        Assert.False(await service.UpdateAsync(new ProductFormViewModel { Id = 999, Name = "x", Category = "c", Price = 1m }));
    }
}
