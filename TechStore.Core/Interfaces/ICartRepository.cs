using TechStore.Core.Models;

namespace TechStore.Core.Interfaces;

public interface ICartRepository
{
    Task<Cart?> GetCartAsync(string cartId);
    Task<Cart> UpdateCartAsync(Cart cart);
    Task<bool> DeleteCartAsync(string cartId);
}