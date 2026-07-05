using Microsoft.EntityFrameworkCore;
using ProductManagementPanel.Data;
using ProductManagementPanel.Models;
using ProductManagementPanel.Services;
using ProductManagementPanel.ViewModels;
using Xunit;

namespace ProductManagementPanel.Tests;

public class CategoryServiceTests
{
    private static CategoryService Build(ApplicationDbContext ctx) => new(
        TestFactory.Repo<Category>(ctx),
        TestFactory.Repo<Product>(ctx),
        TestFactory.CurrentUser().Object,
        TestFactory.Audit().Object);

    [Fact]
    public async Task CreateAsync_persists_and_trims_name()
    {
        using var ctx = TestFactory.NewContext();
        var service = Build(ctx);

        var created = await service.CreateAsync(new CategoryFormViewModel { Name = "  Hidrolik  ", Description = "x" });

        var saved = await ctx.Categories.FindAsync(created.Id);
        Assert.Equal("Hidrolik", saved!.Name);
    }

    [Fact]
    public async Task NameExistsAsync_is_case_insensitive()
    {
        using var ctx = TestFactory.NewContext();
        var service = Build(ctx);
        await service.CreateAsync(new CategoryFormViewModel { Name = "Kompresör" });

        Assert.True(await service.NameExistsAsync("kompresör"));
        Assert.False(await service.NameExistsAsync("Jeneratör"));
    }

    [Fact]
    public async Task NameExistsAsync_excludes_the_edited_row()
    {
        using var ctx = TestFactory.NewContext();
        var service = Build(ctx);
        var created = await service.CreateAsync(new CategoryFormViewModel { Name = "Torna" });

        // Same name, same id → not a conflict (editing itself).
        Assert.False(await service.NameExistsAsync("Torna", excludeId: created.Id));
    }

    [Fact]
    public async Task UpdateAsync_renames_category_and_reassigns_products()
    {
        using var ctx = TestFactory.NewContext();
        var service = Build(ctx);
        var cat = await service.CreateAsync(new CategoryFormViewModel { Name = "Eski Kategori" });
        ctx.Products.Add(new Product { Name = "Ürün", Category = "Eski Kategori", Price = 1m });
        await ctx.SaveChangesAsync();

        var ok = await service.UpdateAsync(new CategoryFormViewModel { Id = cat.Id, Name = "Yeni Kategori" });

        Assert.True(ok);
        var product = ctx.Products.Single();
        Assert.Equal("Yeni Kategori", product.Category); // rename cascaded to the product
    }

    [Fact]
    public async Task SoftDeleteAsync_flags_deleted()
    {
        using var ctx = TestFactory.NewContext();
        var service = Build(ctx);
        var cat = await service.CreateAsync(new CategoryFormViewModel { Name = "Silinecek" });

        var ok = await service.SoftDeleteAsync(cat.Id);

        Assert.True(ok);
        Assert.Empty(await service.GetNamesAsync()); // hidden by the soft-delete filter
        Assert.True(ctx.Categories.IgnoreQueryFilters().Single().IsDeleted);
    }

    [Fact]
    public async Task GetListAsync_counts_products_per_category()
    {
        using var ctx = TestFactory.NewContext();
        var service = Build(ctx);
        await service.CreateAsync(new CategoryFormViewModel { Name = "CNC" });
        ctx.Products.Add(new Product { Name = "A", Category = "CNC", Price = 1m });
        ctx.Products.Add(new Product { Name = "B", Category = "CNC", Price = 1m });
        await ctx.SaveChangesAsync();

        var list = await service.GetListAsync();

        Assert.Equal(2, list.Single().ProductCount);
    }
}
