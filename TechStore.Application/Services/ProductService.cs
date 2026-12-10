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

public class ProductService : IProductService
{
    private readonly IProductRepository _productRepository;
    private readonly ICacheService _cacheService;

    public ProductService(IProductRepository productRepository, ICacheService cacheService)
    {
        _productRepository = productRepository;
        _cacheService = cacheService;
    }

    private static string GetCacheKey(string id) => $"product:{id}";

    public async Task<PagedResultDto<Product>> GetProductsAsync(ProductFilterDto filter)
    {
        return await _productRepository.GetFilteredAsync(filter);
    }

    public async Task<Product?> GetProductByIdAsync(string id)
    {
        var cacheKey = GetCacheKey(id);
        var cachedProduct = await _cacheService.GetAsync<Product>(cacheKey);
        if (cachedProduct is not null)
            return cachedProduct;

        var product = await _productRepository.GetByIdAsync(id);
        if (product is not null)
            await _cacheService.SetAsync(cacheKey, product, TimeSpan.FromMinutes(10));

        return product;
    }

    public async Task<Product> CreateProductAsync(ProductCreateDto dto)
    {
        var product = new Product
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

        return await _productRepository.CreateAsync(product);
    }

    public async Task<bool> UpdateProductAsync(string id, ProductUpdateDto dto)
    {
        var existing = await _productRepository.GetByIdAsync(id);
        if (existing is null) return false;

        existing.Name = dto.Name;
        existing.Category = dto.Category;
        existing.Brand = dto.Brand;
        existing.Price = dto.Price;
        existing.Stock = dto.Stock;
        existing.ImageUrl = dto.ImageUrl;
        existing.Attributes = NormalizeAttributes(dto.Attributes);

        var updated = await _productRepository.UpdateAsync(id, existing);
        if (updated)
            await _cacheService.RemoveAsync(GetCacheKey(id));

        return updated;
    }

    public async Task<bool> DeleteProductAsync(string id)
    {
        var deleted = await _productRepository.DeleteAsync(id);
        if (deleted)
            await _cacheService.RemoveAsync(GetCacheKey(id));

        return deleted;
    }

    public async Task<bool> AddReviewAsync(string productId, ReviewCreateDto dto)
    {
        var product = await _productRepository.GetByIdAsync(productId);
        if (product is null) return false;

        var review = new Review
        {
            Author = dto.Author,
            Rating = Math.Clamp(dto.Rating, 1, 5),
            Comment = dto.Comment,
            CreatedAt = DateTime.UtcNow
        };

        var totalRating = product.Reviews.Sum(r => r.Rating) + review.Rating;
        var newAverage = Math.Round((double)totalRating / (product.Reviews.Count + 1), 2);

        var added = await _productRepository.AddReviewAsync(productId, review, newAverage);
        if (added)
            await _cacheService.RemoveAsync(GetCacheKey(productId));

        return added;
    }

    // Конвертує System.Text.Json.JsonElement у примітиви для BSON-серіалізації MongoDB
    private static Dictionary<string, object> NormalizeAttributes(Dictionary<string, object> attributes)
    {
        var result = new Dictionary<string, object>();
        foreach (var (key, value) in attributes)
        {
            result[key] = value is JsonElement element ? ConvertJsonElement(element) : value;
        }
        return result;
    }

    private static object ConvertJsonElement(JsonElement element) => element.ValueKind switch
    {
        JsonValueKind.String => element.GetString() ?? string.Empty,
        JsonValueKind.Number => element.TryGetInt64(out var l) ? l : element.GetDouble(),
        JsonValueKind.True => true,
        JsonValueKind.False => false,
        JsonValueKind.Array => element.EnumerateArray().Select(ConvertJsonElement).ToList(),
        _ => element.ToString()
    };
}