using MongoDB.Bson;
using MongoDB.Driver;
using TechStore.Core.Dtos;
using TechStore.Core.Interfaces;
using TechStore.Core.Models;

namespace TechStore.Infrastructure.Repositories;

public class ProductRepository(IMongoDatabase database)
    : MongoRepository<Product>(database, "products"), IProductRepository
{
    public async Task<PagedResultDto<Product>> GetFilteredAsync(ProductFilterDto filter)
    {
        FilterDefinitionBuilder<Product>? filterBuilder = Builders<Product>.Filter;
        List<FilterDefinition<Product>> filters = [];

        if (!string.IsNullOrWhiteSpace(filter.Search))
        {
            BsonRegularExpression regex = new BsonRegularExpression(filter.Search, "i");
            filters.Add(filterBuilder.Or(
                filterBuilder.Regex(p => p.Name, regex),
                filterBuilder.Regex(p => p.Brand, regex)
            ));
        }

        if (!string.IsNullOrWhiteSpace(filter.Category))
            filters.Add(filterBuilder.Eq(p => p.Category, filter.Category));

        if (!string.IsNullOrWhiteSpace(filter.Brand))
            filters.Add(filterBuilder.Eq(p => p.Brand, filter.Brand));

        if (filter.MinPrice.HasValue)
            filters.Add(filterBuilder.Gte(p => p.Price, filter.MinPrice.Value));

        if (filter.MaxPrice.HasValue)
            filters.Add(filterBuilder.Lte(p => p.Price, filter.MaxPrice.Value));

        if (filter.InStock == true)
            filters.Add(filterBuilder.Gt(p => p.Stock, 0));

        FilterDefinition<Product>? combinedFilter = filters.Count > 0
            ? filterBuilder.And(filters)
            : filterBuilder.Empty;

        SortDefinition<Product>? sortDefinition = filter.SortBy?.ToLower() switch
        {
            "price_asc" => Builders<Product>.Sort.Ascending(p => p.Price),
            "price_desc" => Builders<Product>.Sort.Descending(p => p.Price),
            "rating_desc" => Builders<Product>.Sort.Descending(p => p.AverageRating),
            _ => Builders<Product>.Sort.Descending(p => p.CreatedAt)
        };

        int page = Math.Max(1, filter.Page);
        int pageSize = Math.Clamp(filter.PageSize, 1, 50);

        long totalCount = await Collection.CountDocumentsAsync(combinedFilter);
        List<Product>? items = await Collection
            .Find(combinedFilter)
            .Sort(sortDefinition)
            .Skip((page - 1) * pageSize)
            .Limit(pageSize)
            .ToListAsync();

        return new PagedResultDto<Product>
        {
            Items = items,
            TotalCount = totalCount,
            Page = page,
            PageSize = pageSize
        };
    }

    public async Task<bool> AddReviewAsync(string productId, Review review, double newAverageRating)
    {
        if (!ObjectId.TryParse(productId, out _)) return false;

        FilterDefinition<Product>? filter = Builders<Product>.Filter.Eq(p => p.Id, productId);
        UpdateDefinition<Product>? update = Builders<Product>.Update
            .Push(p => p.Reviews, review)
            .Set(p => p.AverageRating, newAverageRating);

        UpdateResult? result = await Collection.UpdateOneAsync(filter, update);
        return result.ModifiedCount > 0;
    }
}