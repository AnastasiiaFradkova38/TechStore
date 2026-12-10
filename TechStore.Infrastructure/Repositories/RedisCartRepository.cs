using System.Text.Json;
using StackExchange.Redis;
using TechStore.Core.Interfaces;
using TechStore.Core.Models;

namespace TechStore.Infrastructure.Repositories;

public class RedisCartRepository : ICartRepository
{
    private readonly IDatabase _database;
    private static readonly TimeSpan CartExpiration = TimeSpan.FromDays(7);

    public RedisCartRepository(IConnectionMultiplexer redis)
    {
        _database = redis.GetDatabase();
    }

    private static string GetKey(string cartId) => $"cart:{cartId}";

    public async Task<Cart?> GetCartAsync(string cartId)
    {
        var data = await _database.StringGetAsync(GetKey(cartId));
        return data.IsNullOrEmpty ? null : JsonSerializer.Deserialize<Cart>(data!);
    }

    public async Task<Cart> UpdateCartAsync(Cart cart)
    {
        var serialized = JsonSerializer.Serialize(cart);
        await _database.StringSetAsync(GetKey(cart.Id), serialized, CartExpiration);
        return cart;
    }

    public async Task<bool> DeleteCartAsync(string cartId)
    {
        return await _database.KeyDeleteAsync(GetKey(cartId));
    }
}