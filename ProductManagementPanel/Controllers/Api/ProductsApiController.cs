using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ProductManagementPanel.Dtos;
using ProductManagementPanel.Models;
using ProductManagementPanel.Services;
using ProductManagementPanel.ViewModels;

namespace ProductManagementPanel.Controllers.Api;

/// <summary>
/// JWT-protected products API. Reuses the same <see cref="IProductService"/>
/// as the MVC UI, so business rules (audit, soft-delete, audit stamping) are
/// identical across both surfaces.
/// </summary>
[ApiController]
[Route("api/products")]
[Produces("application/json")]
[Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
public class ProductsApiController : ControllerBase
{
    private readonly IProductService _productService;

    public ProductsApiController(IProductService productService)
    {
        _productService = productService;
    }

    private static ProductDto ToDto(Product p) =>
        new(p.Id, p.Name, p.Description, p.Price, p.StockQuantity, p.Category, p.CreatedAt);

    /// <summary>Paged list of products (optional search / category filter).</summary>
    [HttpGet]
    public async Task<ActionResult> GetAll(string? search, string? category, int page = 1, int pageSize = 20)
    {
        var result = await _productService.GetListAsync(new ProductQueryOptions
        {
            Search = search,
            Category = category,
            Page = page < 1 ? 1 : page,
            PageSize = pageSize
        });

        return Ok(new
        {
            total = result.Products.TotalCount,
            page = result.Products.PageIndex,
            pageSize,
            items = result.Products.Items.Select(ToDto)
        });
    }

    /// <summary>A single product by id.</summary>
    [HttpGet("{id:int}")]
    [ProducesResponseType(typeof(ProductDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ProductDto>> Get(int id)
    {
        var product = await _productService.GetByIdAsync(id);
        return product is null ? NotFound() : Ok(ToDto(product));
    }

    /// <summary>Creates a product (CreatedBy is taken from the JWT).</summary>
    [HttpPost]
    [ProducesResponseType(typeof(ProductDto), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<ProductDto>> Create([FromBody] ProductFormViewModel model)
    {
        if (!ModelState.IsValid) return ValidationProblem(ModelState);

        var product = await _productService.CreateAsync(model);
        return CreatedAtAction(nameof(Get), new { id = product.Id }, ToDto(product));
    }

    /// <summary>Soft-deletes a product.</summary>
    [HttpDelete("{id:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Delete(int id)
    {
        var deleted = await _productService.SoftDeleteAsync(id);
        return deleted ? NoContent() : NotFound();
    }
}
