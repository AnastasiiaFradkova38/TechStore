using Microsoft.AspNetCore.Mvc;
using TechStore.Application.Services;
using TechStore.Core.Dtos;
using TechStore.Core.Models;

namespace TechStore.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ProductsController(IProductService productService) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> GetProducts([FromQuery] ProductFilterDto filter)
    {
        PagedResultDto<Product> result = await productService.GetProductsAsync(filter);
        return Ok(result);
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetProductById(string id)
    {
        Product? product = await productService.GetProductByIdAsync(id);
        return product is null ? NotFound() : Ok(product);
    }

    [HttpPost]
    public async Task<IActionResult> CreateProduct([FromBody] ProductCreateDto dto)
    {
        Product created = await productService.CreateProductAsync(dto);
        return CreatedAtAction(nameof(GetProductById), new { id = created.Id }, created);
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> UpdateProduct(string id, [FromBody] ProductUpdateDto dto)
    {
        bool updated = await productService.UpdateProductAsync(id, dto);
        return updated ? NoContent() : NotFound();
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteProduct(string id)
    {
        bool deleted = await productService.DeleteProductAsync(id);
        return deleted ? NoContent() : NotFound();
    }

    [HttpPost("{id}/reviews")]
    public async Task<IActionResult> AddReview(string id, [FromBody] ReviewCreateDto dto)
    {
        bool added = await productService.AddReviewAsync(id, dto);
        return added ? Ok() : NotFound();
    }
}