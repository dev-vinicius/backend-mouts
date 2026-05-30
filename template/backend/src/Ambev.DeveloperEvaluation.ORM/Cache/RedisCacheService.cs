using Ambev.DeveloperEvaluation.Application.Common.Caching;
using Microsoft.Extensions.Options;
using StackExchange.Redis;
using System.Text.Json;

namespace Ambev.DeveloperEvaluation.ORM.Cache;

public class RedisCacheService : ICacheService, IDisposable
{
    private static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web);
    private readonly ConnectionMultiplexer _connection;
    private readonly IDatabase _database;

    public RedisCacheService(IOptions<CacheOptions> options)
    {
        _connection = ConnectionMultiplexer.Connect(options.Value.ConnectionString);
        _database = _connection.GetDatabase();
    }

    public async Task<T?> GetAsync<T>(string key, CancellationToken cancellationToken = default)
    {
        var value = await _database.StringGetAsync(key);
        return value.HasValue ? JsonSerializer.Deserialize<T>(value!, JsonOptions) : default;
    }

    public Task SetAsync<T>(string key, T value, TimeSpan expiration, CancellationToken cancellationToken = default)
    {
        var json = JsonSerializer.Serialize(value, JsonOptions);
        return _database.StringSetAsync(key, json, expiration);
    }

    public Task RemoveAsync(string key, CancellationToken cancellationToken = default)
    {
        return _database.KeyDeleteAsync(key);
    }

    public async Task<long> IncrementAsync(string key, CancellationToken cancellationToken = default)
    {
        return await _database.StringIncrementAsync(key);
    }

    public void Dispose()
    {
        _connection.Dispose();
    }
}
