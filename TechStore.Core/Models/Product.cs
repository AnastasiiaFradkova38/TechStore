using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace TechStore.Core.Models;

public class Product
{
    [BsonId]
    [BsonRepresentation(BsonType.ObjectId)]
    public string Id { get; set; } = string.Empty;

    public string Name { get; set; } = string.Empty;
    public string Category { get; set; } = string.Empty;
    public string Brand { get; set; } = string.Empty;

    [BsonRepresentation(BsonType.Decimal128)]
    public decimal Price { get; set; }
    public int Stock { get; set; }
    public string? ImageUrl { get; set; }
    public double AverageRating { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    // Динамічні характеристики (CPU, RAM, діагональ тощо)
    public Dictionary<string, object> Attributes { get; set; } = new();

    // Вкладені відгуки
    public List<Review> Reviews { get; set; } = new();
}