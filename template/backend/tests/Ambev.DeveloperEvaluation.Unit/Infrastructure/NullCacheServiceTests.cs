using Ambev.DeveloperEvaluation.ORM.Cache;
using FluentAssertions;
using Xunit;

namespace Ambev.DeveloperEvaluation.Unit.Infrastructure;

public class NullCacheServiceTests
{
    [Fact(DisplayName = "Given null cache when getting value then returns default")]
    public async Task GetAsync_ReturnsDefault()
    {
        var cache = new NullCacheService();

        var result = await cache.GetAsync<string>("key");

        result.Should().BeNull();
    }

    [Fact(DisplayName = "Given null cache when mutating cache then completes without side effects")]
    public async Task MutatingMethods_CompleteSuccessfully()
    {
        var cache = new NullCacheService();

        await cache.SetAsync("key", new { Value = 1 }, TimeSpan.FromMinutes(1));
        await cache.RemoveAsync("key");
        var version = await cache.IncrementAsync("version");

        version.Should().Be(0);
    }
}
