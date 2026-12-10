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

public class CartService(ICartRepository cartRepository, IProductRepository productRepository)
    : ICartService
{
    public async Task<Cart> GetCartAsync(string cartId)
    {
        return await cartRepository.GetCartAsync(cartId) ?? new Cart { Id = cartId };
    }

    public async Task<Cart?> AddItemAsync(string cartId, CartItemDto itemDto)
    {
        if (itemDto.Quantity <= 0) return null;

        Product? product = await productRepository.GetByIdAsync(itemDto.ProductId);
        if (product is null) return null;

        Cart cart = await GetCartAsync(cartId);
        CartItem? existingItem = cart.Items.FirstOrDefault(i => i.ProductId == itemDto.ProductId);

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

        return await cartRepository.UpdateCartAsync(cart);
    }

    public async Task<Cart> RemoveItemAsync(string cartId, string productId)
    {
        Cart cart = await GetCartAsync(cartId);
        cart.Items.RemoveAll(i => i.ProductId == productId);
        return await cartRepository.UpdateCartAsync(cart);
    }

    public async Task<bool> ClearCartAsync(string cartId)
    {
        return await cartRepository.DeleteCartAsync(cartId);
    }
}