using Microsoft.AspNetCore.Mvc;
using TechStore.Application.Services;
using TechStore.Core.Dtos;
using TechStore.Core.Models;

namespace TechStore.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class CartController(ICartService cartService) : ControllerBase
{
    [HttpGet("{cartId}")]
    public async Task<IActionResult> GetCart(string cartId)
    {
        Cart cart = await cartService.GetCartAsync(cartId);
        return Ok(cart);
    }

    [HttpPost("{cartId}/items")]
    public async Task<IActionResult> AddItemToCart(string cartId, [FromBody] CartItemDto itemDto)
    {
        Cart? cart = await cartService.AddItemAsync(cartId, itemDto);
        return cart is null ? BadRequest("Product not found or invalid quantity.") : Ok(cart);
    }

    [HttpDelete("{cartId}/items/{productId}")]
    public async Task<IActionResult> RemoveItemFromCart(string cartId, string productId)
    {
        Cart cart = await cartService.RemoveItemAsync(cartId, productId);
        return Ok(cart);
    }

    [HttpDelete("{cartId}")]
    public async Task<IActionResult> ClearCart(string cartId)
    {
        await cartService.ClearCartAsync(cartId);
        return NoContent();
    }
}