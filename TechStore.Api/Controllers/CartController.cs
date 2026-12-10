using Microsoft.AspNetCore.Mvc;
using TechStore.Application.Services;
using TechStore.Core.Dtos;

namespace TechStore.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class CartController : ControllerBase
{
    private readonly ICartService _cartService;

    public CartController(ICartService cartService)
    {
        _cartService = cartService;
    }

    [HttpGet("{cartId}")]
    public async Task<IActionResult> GetCart(string cartId)
    {
        var cart = await _cartService.GetCartAsync(cartId);
        return Ok(cart);
    }

    [HttpPost("{cartId}/items")]
    public async Task<IActionResult> AddItemToCart(string cartId, [FromBody] CartItemDto itemDto)
    {
        var cart = await _cartService.AddItemAsync(cartId, itemDto);
        return cart is null ? BadRequest("Product not found or invalid quantity.") : Ok(cart);
    }

    [HttpDelete("{cartId}/items/{productId}")]
    public async Task<IActionResult> RemoveItemFromCart(string cartId, string productId)
    {
        var cart = await _cartService.RemoveItemAsync(cartId, productId);
        return Ok(cart);
    }

    [HttpDelete("{cartId}")]
    public async Task<IActionResult> ClearCart(string cartId)
    {
        await _cartService.ClearCartAsync(cartId);
        return NoContent();
    }
}