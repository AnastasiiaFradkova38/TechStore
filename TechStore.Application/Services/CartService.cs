using TechStore.Core.Dtos;
using TechStore.Core.Interfaces;
using TechStore.Core.Models;

namespace TechStore.Application.Services;

public interface ICartService
{
    Task<Cart> GetCartAsync(string cartId);
    Task<Cart?> AddItemAsync(string cartId, CartItemDto itemDto);
    Task<Cart> RemoveItemAsync(string cartId, string productId);
    Task<bool> ClearCartAsync(string cartId);
}

public class CartService : ICartService
{
    private readonly ICartRepository _cartRepository;
    private readonly IProductRepository _productRepository;

    public CartService(ICartRepository cartRepository, IProductRepository productRepository)
    {
        _cartRepository = cartRepository;
        _productRepository = productRepository;
    }

    public async Task<Cart> GetCartAsync(string cartId)
    {
        return await _cartRepository.GetCartAsync(cartId) ?? new Cart { Id = cartId };
    }

    public async Task<Cart?> AddItemAsync(string cartId, CartItemDto itemDto)
    {
        if (itemDto.Quantity <= 0) return null;

        var product = await _productRepository.GetByIdAsync(itemDto.ProductId);
        if (product is null) return null;

        var cart = await GetCartAsync(cartId);
        var existingItem = cart.Items.FirstOrDefault(i => i.ProductId == itemDto.ProductId);

        if (existingItem is not null)
        {
            existingItem.Quantity += itemDto.Quantity;
            existingItem.Price = product.Price;
        }
        else
        {
            cart.Items.Add(new CartItem
            {
                ProductId = product.Id,
                ProductName = product.Name,
                Price = product.Price,
                Quantity = itemDto.Quantity
            });
        }

        return await _cartRepository.UpdateCartAsync(cart);
    }

    public async Task<Cart> RemoveItemAsync(string cartId, string productId)
    {
        var cart = await GetCartAsync(cartId);
        cart.Items.RemoveAll(i => i.ProductId == productId);
        return await _cartRepository.UpdateCartAsync(cart);
    }

    public async Task<bool> ClearCartAsync(string cartId)
    {
        return await _cartRepository.DeleteCartAsync(cartId);
    }
}