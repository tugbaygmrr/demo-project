using ProductManagementPanel.Data;
using ProductManagementPanel.Models;
using ProductManagementPanel.Services;
using ProductManagementPanel.ViewModels;
using Xunit;

namespace ProductManagementPanel.Tests;

public class StockMovementServiceTests
{
    private static StockMovementService Build(ApplicationDbContext ctx) => new(
        TestFactory.Repo<StockMovement>(ctx),
        TestFactory.Repo<Product>(ctx),
        TestFactory.CurrentUser("depo@example.com").Object,
        TestFactory.Audit().Object);

    private static async Task<Product> SeedProduct(ApplicationDbContext ctx, int stock)
    {
        var p = new Product { Name = "Ürün", Category = "CNC", Price = 1m, StockQuantity = stock };
        ctx.Products.Add(p);
        await ctx.SaveChangesAsync();
        return p;
    }

    [Fact]
    public async Task In_movement_increases_stock_and_records_history()
    {
        using var ctx = TestFactory.NewContext();
        var service = Build(ctx);
        var product = await SeedProduct(ctx, 10);

        var (ok, error) = await service.CreateAsync(new StockMovementFormViewModel
        {
            ProductId = product.Id, Type = StockMovementType.In, Quantity = 5
        });

        Assert.True(ok);
        Assert.Null(error);
        Assert.Equal(15, (await ctx.Products.FindAsync(product.Id))!.StockQuantity);

        var movement = ctx.StockMovements.Single();
        Assert.Equal(StockMovementType.In, movement.Type);
        Assert.Equal(15, movement.StockAfter);
        Assert.Equal("depo@example.com", movement.CreatedBy);
    }

    [Fact]
    public async Task Out_movement_decreases_stock()
    {
        using var ctx = TestFactory.NewContext();
        var service = Build(ctx);
        var product = await SeedProduct(ctx, 10);

        var (ok, _) = await service.CreateAsync(new StockMovementFormViewModel
        {
            ProductId = product.Id, Type = StockMovementType.Out, Quantity = 4
        });

        Assert.True(ok);
        Assert.Equal(6, (await ctx.Products.FindAsync(product.Id))!.StockQuantity);
    }

    [Fact]
    public async Task Out_movement_exceeding_stock_is_rejected_and_leaves_stock_untouched()
    {
        using var ctx = TestFactory.NewContext();
        var service = Build(ctx);
        var product = await SeedProduct(ctx, 3);

        var (ok, error) = await service.CreateAsync(new StockMovementFormViewModel
        {
            ProductId = product.Id, Type = StockMovementType.Out, Quantity = 5
        });

        Assert.False(ok);
        Assert.NotNull(error);
        Assert.Equal(3, (await ctx.Products.FindAsync(product.Id))!.StockQuantity); // unchanged
        Assert.Empty(ctx.StockMovements); // no movement recorded
    }

    [Fact]
    public async Task CreateAsync_returns_error_when_product_missing()
    {
        using var ctx = TestFactory.NewContext();
        var service = Build(ctx);

        var (ok, error) = await service.CreateAsync(new StockMovementFormViewModel
        {
            ProductId = 12345, Type = StockMovementType.In, Quantity = 1
        });

        Assert.False(ok);
        Assert.NotNull(error);
    }
}
