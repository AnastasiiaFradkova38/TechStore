using System.Text.Json;
using TechStore.Core.Dtos;
using TechStore.Core.Interfaces;
using TechStore.Core.Models;

namespace TechStore.Application.Services;

public interface IProductService
{
    Task<PagedResultDto<Product>> GetProductsAsync(ProductFilterDto filter);
    Task<Product?> GetProductByIdAsync(string id);
    Task<Product> CreateProductAsync(ProductCreateDto dto);
    Task<bool> UpdateProductAsync(string id, ProductUpdateDto dto);
    Task<bool> DeleteProductAsync(string id);
    Task<bool> AddReviewAsync(string productId, ReviewCreateDto dto);
}

public class ProductService(IProductRepository productRepository, ICacheService cacheService)
    : IProductService
{
    private static string GetCacheKey(string id) => $"product:{id}";

    public async Task<PagedResultDto<Product>> GetProductsAsync(ProductFilterDto filter)
    {
        return await productRepository.GetFilteredAsync(filter);
    }

    public async Task<Product?> GetProductByIdAsync(string id)
    {
        string cacheKey = GetCacheKey(id);
        Product? cachedProduct = await cacheService.GetAsync<Product>(cacheKey);
        if (cachedProduct is not null)
            return cachedProduct;

        Product? product = await productRepository.GetByIdAsync(id);
        if (product is not null)
            await cacheService.SetAsync(cacheKey, product, TimeSpan.FromMinutes(10));

        return product;
    }

    public async Task<Product> CreateProductAsync(ProductCreateDto dto)
    {
        Product product = new Product
        {
            Name = dto.Name,
            Category = dto.Category,
            Brand = dto.Brand,
            Price = dto.Price,
            Stock = dto.Stock,
            ImageUrl = dto.ImageUrl,
            Attributes = NormalizeAttributes(dto.Attributes),
            CreatedAt = DateTime.UtcNow
        };

        return await productRepository.CreateAsync(product);
    }

    public async Task<bool> UpdateProductAsync(string id, ProductUpdateDto dto)
    {
        Product? existing = await productRepository.GetByIdAsync(id);
        if (existing is null) return false;

        existing.Name = dto.Name;
        existing.Category = dto.Category;
        existing.Brand = dto.Brand;
        existing.Price = dto.Price;
        existing.Stock = dto.Stock;
        existing.ImageUrl = dto.ImageUrl;
        existing.Attributes = NormalizeAttributes(dto.Attributes);

        bool updated = await productRepository.UpdateAsync(id, existing);
        if (updated)
            await cacheService.RemoveAsync(GetCacheKey(id));

        return updated;
    }

    public async Task<bool> DeleteProductAsync(string id)
    {
        bool deleted = await productRepository.DeleteAsync(id);
        if (deleted)
            await cacheService.RemoveAsync(GetCacheKey(id));

        return deleted;
    }

    public async Task<bool> AddReviewAsync(string productId, ReviewCreateDto dto)
    {
        Product? product = await productRepository.GetByIdAsync(productId);
        if (product is null) return false;

        Review review = new Review
        {
            Author = dto.Author,
            Rating = Math.Clamp(dto.Rating, 1, 5),
            Comment = dto.Comment,
            CreatedAt = DateTime.UtcNow
        };

        int totalRating = product.Reviews.Sum(r => r.Rating) + review.Rating;
        double newAverage = Math.Round((double)totalRating / (product.Reviews.Count + 1), 2);

        bool added = await productRepository.AddReviewAsync(productId, review, newAverage);
        if (added)
            await cacheService.RemoveAsync(GetCacheKey(productId));

        return added;
    }

    private static Dictionary<string, object> NormalizeAttributes(Dictionary<string, object> attributes)
    {
        Dictionary<string, object> result = new Dictionary<string, object>();
        foreach ((string key, object value) in attributes)
        {
            result[key] = value is JsonElement element ? ConvertJsonElement(element) : value;
        }
        return result;
    }

    private static object ConvertJsonElement(JsonElement element) => element.ValueKind switch
    {
        JsonValueKind.String => element.GetString() ?? string.Empty,
        JsonValueKind.Number => element.TryGetInt64(out long l) ? l : element.GetDouble(),
        JsonValueKind.True => true,
        JsonValueKind.False => false,
        JsonValueKind.Array => element.EnumerateArray().Select(ConvertJsonElement).ToList(),
        _ => element.ToString()
    };
}