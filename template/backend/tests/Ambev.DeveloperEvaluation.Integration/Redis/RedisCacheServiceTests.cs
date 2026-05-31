using Ambev.DeveloperEvaluation.ORM.Cache;
using Microsoft.Extensions.Options;
using StackExchange.Redis;
using Xunit;

namespace Ambev.DeveloperEvaluation.Integration.Redis;

public class RedisCacheServiceTests
{
    [Fact(DisplayName = "Given Redis is available when using cache service then stores reads increments and removes values")]
    public async Task RedisCacheService_StoresReadsIncrementsAndRemovesValues()
    {
        var connectionString = Support.IntegrationTestConfiguration.GetRedisConnectionString();
        if (!await CanConnectAsync(connectionString))
        {
            return;
        }

        using var cache = new RedisCacheService(Options.Create(new CacheOptions
        {
            Enabled = true,
            ConnectionString = connectionString,
            SalesExpirationMinutes = 5
        }));

        var valueKey = $"integration:cache:{Guid.NewGuid():N}";
        var versionKey = $"integration:version:{Guid.NewGuid():N}";

        try
        {
            await cache.SetAsync(valueKey, new CachedPayload("cached-value"), TimeSpan.FromMinutes(1));
            var cached = await cache.GetAsync<CachedPayload>(valueKey);

            Assert.NotNull(cached);
            Assert.Equal("cached-value", cached!.Value);
            Assert.Equal(1, await cache.IncrementAsync(versionKey));
            Assert.Equal(2, await cache.IncrementAsync(versionKey));

            await cache.RemoveAsync(valueKey);
            Assert.Null(await cache.GetAsync<CachedPayload>(valueKey));
        }
        finally
        {
            await cache.RemoveAsync(valueKey);
            await cache.RemoveAsync(versionKey);
        }
    }

    private sealed record CachedPayload(string Value);

    private static async Task<bool> CanConnectAsync(string connectionString)
    {
        try
        {
            using var timeout = new CancellationTokenSource(TimeSpan.FromSeconds(3));
            using var connection = await ConnectionMultiplexer.ConnectAsync(connectionString);
            return await connection.GetDatabase().PingAsync() < TimeSpan.FromSeconds(3);
        }
        catch
        {
            return false;
        }
    }
}
