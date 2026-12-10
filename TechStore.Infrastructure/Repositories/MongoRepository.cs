using MongoDB.Bson;
using MongoDB.Driver;
using TechStore.Core.Interfaces;

namespace TechStore.Infrastructure.Repositories;

public class MongoRepository<T>(IMongoDatabase database, string collectionName) : IRepository<T>
    where T : class
{
    protected readonly IMongoCollection<T> Collection = database.GetCollection<T>(collectionName);

    public async Task<List<T>> GetAllAsync()
    {
        return await Collection.Find(_ => true).ToListAsync();
    }

    public async Task<T?> GetByIdAsync(string id)
    {
        if (!ObjectId.TryParse(id, out _)) return null;
        FilterDefinition<T>? filter = Builders<T>.Filter.Eq("_id", ObjectId.Parse(id));
        return await Collection.Find(filter).FirstOrDefaultAsync();
    }

    public async Task<T> CreateAsync(T entity)
    {
        await Collection.InsertOneAsync(entity);
        return entity;
    }

    public async Task<bool> UpdateAsync(string id, T entity)
    {
        if (!ObjectId.TryParse(id, out _)) return false;
        FilterDefinition<T>? filter = Builders<T>.Filter.Eq("_id", ObjectId.Parse(id));
        ReplaceOneResult? result = await Collection.ReplaceOneAsync(filter, entity);
        return result.MatchedCount > 0;
    }

    public async Task<bool> DeleteAsync(string id)
    {
        if (!ObjectId.TryParse(id, out _)) return false;
        FilterDefinition<T>? filter = Builders<T>.Filter.Eq("_id", ObjectId.Parse(id));
        DeleteResult? result = await Collection.DeleteOneAsync(filter);
        return result.DeletedCount > 0;
    }
}