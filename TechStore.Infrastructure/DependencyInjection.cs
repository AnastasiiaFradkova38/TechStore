using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using MongoDB.Driver;
using StackExchange.Redis;
using TechStore.Core.Interfaces;
using TechStore.Infrastructure.Repositories;
using TechStore.Infrastructure.Services;
using TechStore.Infrastructure.Settings;
using TechStore.Infrastructure.Data;

namespace TechStore.Infrastructure;

public static class DependencyInjection
{
    public static async Task InitializeMongoDbAsync(this IServiceProvider services)
    {
        using var scope = services.CreateScope();
        var database = scope.ServiceProvider.GetRequiredService<IMongoDatabase>();
        await MongoDbInitializer.InitializeAsync(database);
    }

    public static IServiceCollection AddInfrastructure(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        // MongoDB
        var mongoSettings = configuration
            .GetSection("MongoDbSettings")
            .Get<MongoDbSettings>() ?? throw new InvalidOperationException("MongoDbSettings is missing.");

        services.AddSingleton<IMongoClient>(_ => new MongoClient(mongoSettings.ConnectionString));
        services.AddScoped<IMongoDatabase>(sp =>
            sp.GetRequiredService<IMongoClient>().GetDatabase(mongoSettings.DatabaseName));

        // Redis
        var redisSettings = configuration
            .GetSection("RedisSettings")
            .Get<RedisSettings>() ?? throw new InvalidOperationException("RedisSettings is missing.");

        services.AddSingleton<IConnectionMultiplexer>(_ =>
            ConnectionMultiplexer.Connect(redisSettings.ConnectionString));

        // Repositories & Services
        services.AddScoped<IProductRepository, ProductRepository>();
        services.AddScoped<ICartRepository, RedisCartRepository>();
        services.AddScoped<ICacheService, RedisCacheService>();

        return services;
    }
}