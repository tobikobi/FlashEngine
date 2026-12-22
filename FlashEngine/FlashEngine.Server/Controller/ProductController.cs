using FlashEngine.Domain.Model;
using FlashEngine.DomainService.Interface;
using FlashEngine.Server.DTOs;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FlashEngine.Server.Controller;

[Route("api/[controller]")]
[ApiController]
public class ProductController(IProductService productService) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<List<ProductResponse>>> GetAll(CancellationToken ct)
    {
        var products = await productService.GetAllProductAsync(ct);
        var response = products.Select(ToResponse).ToList();
        return Ok(response);
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<ProductResponse>> GetById(int id, CancellationToken ct)
    {
        var product = await productService.GetByIdAsync(id, ct);
        if (product is null)
            return NotFound(new { error = $"Product {id} not found." });

        return Ok(ToResponse(product));
    }

    [HttpPost]
    [Authorize(Roles = "Admin")]
    public async Task<ActionResult<ProductResponse>> Create([FromBody] CreateProductRequest request, CancellationToken ct)
    {
        var product = new Product
        {
            ProductName = request.ProductName,
            ProductPrice = request.ProductPrice,
            ProductStock = request.ProductStock,
            SaleStartUtc = request.SaleStartUtc,
            SaleEndUtc = request.SaleEndUtc
        };

        var created = await productService.CreateProductAsync(product, ct);
        return CreatedAtAction(nameof(GetById), new { id = created.ProductId }, ToResponse(created));
    }

    [HttpPut("{id:int}")]
    [Authorize(Roles = "Admin")]
    public async Task<ActionResult<ProductResponse>> Update(int id, [FromBody] UpdateProductRequest request, CancellationToken ct)
    {
        var product = new Product
        {
            ProductId = id,
            ProductName = request.ProductName,
            ProductPrice = request.ProductPrice,
            ProductStock = request.ProductStock,
            SaleStartUtc = request.SaleStartUtc,
            SaleEndUtc = request.SaleEndUtc
        };

        var updated = await productService.UpdateProductAsync(product, ct);
        if (updated is null)
            return NotFound(new { error = $"Product {id} not found." });

        return Ok(ToResponse(updated));
    }

    [HttpDelete("{id:int}")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Delete(int id, CancellationToken ct)
    {
        var deleted = await productService.DeleteProductAsync(id, ct);
        if (!deleted)
            return NotFound(new { error = $"Product {id} not found." });

        return NoContent();
    }

    private static ProductResponse ToResponse(Product p) =>
        new(p.ProductId, p.ProductName, p.ProductPrice, p.ProductStock, p.SaleStartUtc, p.SaleEndUtc);
}
