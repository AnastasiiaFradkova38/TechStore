using MongoDB.Bson;
using MongoDB.Driver;
using TechStore.Core.Models;

namespace TechStore.Infrastructure.Data;

public static class MongoDbInitializer
{
    public static async Task InitializeAsync(IMongoDatabase database)
    {
        var collection = database.GetCollection<Product>("products");

        // 1. Створення індексів для фільтрації та сортування
        var indexModels = new List<CreateIndexModel<Product>>
        {
            new(Builders<Product>.IndexKeys
                .Ascending(p => p.Category)
                .Ascending(p => p.Price)),
            new(Builders<Product>.IndexKeys.Ascending(p => p.Brand)),
            new(Builders<Product>.IndexKeys.Descending(p => p.AverageRating)),
            new(Builders<Product>.IndexKeys.Descending(p => p.CreatedAt))
        };
        await collection.Indexes.CreateManyAsync(indexModels);

        // 2. Початкове заповнення (Seeding), якщо колекція порожня
        var count = await collection.CountDocumentsAsync(_ => true);
        if (count > 0) return;

        var seedProducts = new List<Product>
        {
            new()
            {
                Id = ObjectId.GenerateNewId().ToString(),
                Name = "MacBook Air 13\" M3",
                Category = "Laptops",
                Brand = "Apple",
                Price = 1299.00m,
                Stock = 12,
                ImageUrl = "/images/macbook-air-m3.png",
                AverageRating = 5.0,
                CreatedAt = DateTime.UtcNow.AddDays(-10),
                Attributes = new Dictionary<string, object>
                {
                    ["CPU"] = "Apple M3",
                    ["RAM"] = "16 GB",
                    ["Storage"] = "512 GB SSD",
                    ["Display"] = "13.6\" Liquid Retina",
                    ["WeightKg"] = 1.24
                },
                Reviews = new List<Review>
                {
                    new() { Author = "Alex", Rating = 5, Comment = "Silent, fast, and great battery life." }
                }
            },
            new()
            {
                Id = ObjectId.GenerateNewId().ToString(),
                Name = "ThinkPad X1 Carbon Gen 12",
                Category = "Laptops",
                Brand = "Lenovo",
                Price = 1649.00m,
                Stock = 5,
                ImageUrl = "/images/thinkpad-x1.png",
                AverageRating = 4.5,
                CreatedAt = DateTime.UtcNow.AddDays(-8),
                Attributes = new Dictionary<string, object>
                {
                    ["CPU"] = "Intel Core Ultra 7",
                    ["RAM"] = "32 GB",
                    ["Storage"] = "1 TB SSD",
                    ["Display"] = "14\" OLED 120Hz",
                    ["FingerprintReader"] = true
                },
                Reviews = new List<Review>
                {
                    new() { Author = "Maria", Rating = 5, Comment = "Best keyboard on a laptop." },
                    new() { Author = "John", Rating = 4, Comment = "Pricey, but rock solid build." }
                }
            },
            new()
            {
                Id = ObjectId.GenerateNewId().ToString(),
                Name = "iPhone 16 Pro",
                Category = "Smartphones",
                Brand = "Apple",
                Price = 999.00m,
                Stock = 20,
                ImageUrl = "/images/iphone-16-pro.jpg",
                AverageRating = 4.8,
                CreatedAt = DateTime.UtcNow.AddDays(-6),
                Attributes = new Dictionary<string, object>
                {
                    ["Storage"] = "256 GB",
                    ["ScreenInches"] = 6.3,
                    ["CameraMP"] = "48 MP Triple",
                    ["5G"] = true
                }
            },
            new()
            {
                Id = ObjectId.GenerateNewId().ToString(),
                Name = "Galaxy S25 Ultra",
                Category = "Smartphones",
                Brand = "Samsung",
                Price = 1199.00m,
                Stock = 14,
                ImageUrl = "/images/galaxy-s25-ultra.jpg",
                AverageRating = 4.7,
                CreatedAt = DateTime.UtcNow.AddDays(-5),
                Attributes = new Dictionary<string, object>
                {
                    ["Storage"] = "512 GB",
                    ["ScreenInches"] = 6.9,
                    ["StylusIncluded"] = true,
                    ["BatteryMah"] = 5000
                }
            },
            new()
            {
                Id = ObjectId.GenerateNewId().ToString(),
                Name = "WH-1000XM5 Wireless Headphones",
                Category = "Audio",
                Brand = "Sony",
                Price = 349.99m,
                Stock = 25,
                ImageUrl = "/images/sony-xm5.jpeg",
                AverageRating = 4.9,
                CreatedAt = DateTime.UtcNow.AddDays(-4),
                Attributes = new Dictionary<string, object>
                {
                    ["Connection"] = "Bluetooth 5.2 / 3.5mm",
                    ["ANC"] = true,
                    ["BatteryHours"] = 30,
                    ["WeightGrams"] = 250
                },
                Reviews = new List<Review>
                {
                    new() { Author = "Kate", Rating = 5, Comment = "Noise cancellation is top tier." }
                }
            },
            new()
            {
                Id = ObjectId.GenerateNewId().ToString(),
                Name = "AirPods Pro 2 (USB-C)",
                Category = "Audio",
                Brand = "Apple",
                Price = 249.00m,
                Stock = 0,
                ImageUrl = "/images/airpods-pro-2.jpg",
                AverageRating = 4.6,
                CreatedAt = DateTime.UtcNow.AddDays(-3),
                Attributes = new Dictionary<string, object>
                {
                    ["FormFactor"] = "In-ear",
                    ["ANC"] = true,
                    ["WaterResistance"] = "IP54"
                }
            },
            new()
            {
                Id = ObjectId.GenerateNewId().ToString(),
                Name = "UltraSharp 27 4K USB-C Hub Monitor",
                Category = "Monitors",
                Brand = "Dell",
                Price = 579.50m,
                Stock = 8,
                ImageUrl = "/images/dell-ultrasharp-27.png",
                AverageRating = 4.8,
                CreatedAt = DateTime.UtcNow.AddDays(-2),
                Attributes = new Dictionary<string, object>
                {
                    ["Resolution"] = "3840x2160",
                    ["PanelType"] = "IPS Black",
                    ["RefreshRateHz"] = 60,
                    ["PowerDeliveryWatts"] = 90
                }
            },
            new()
            {
                Id = ObjectId.GenerateNewId().ToString(),
                Name = "MX Master 3S Wireless Mouse",
                Category = "Accessories",
                Brand = "Logitech",
                Price = 99.99m,
                Stock = 30,
                ImageUrl = "/images/mx-master-3s.webp",
                AverageRating = 4.9,
                CreatedAt = DateTime.UtcNow.AddDays(-1),
                Attributes = new Dictionary<string, object>
                {
                    ["DPI"] = 8000,
                    ["MultiDevice"] = 3,
                    ["QuietClicks"] = true,
                    ["Charging"] = "USB-C"
                }
            }
        };

        await collection.InsertManyAsync(seedProducts);
    }
}