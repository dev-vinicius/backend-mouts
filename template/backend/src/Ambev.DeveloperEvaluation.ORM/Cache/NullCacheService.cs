using Ambev.DeveloperEvaluation.Application.Common.Caching;

namespace Ambev.DeveloperEvaluation.ORM.Cache;

public class NullCacheService : ICacheService
{
    public Task<T?> GetAsync<T>(string key, CancellationToken cancellationToken = default)
    {
        return Task.FromResult<T?>(default);
    }

    public Task SetAsync<T>(string key, T value, TimeSpan expiration, CancellationToken cancellationToken = default)
    {
        return Task.CompletedTask;
    }

    public Task RemoveAsync(string key, CancellationToken cancellationToken = default)
    {
        return Task.CompletedTask;
    }

    public Task<long> IncrementAsync(string key, CancellationToken cancellationToken = default)
    {
        return Task.FromResult(0L);
    }
}
