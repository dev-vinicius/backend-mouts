using Ambev.DeveloperEvaluation.Application.Common.Caching;
using Ambev.DeveloperEvaluation.Domain.Repositories;
using Ambev.DeveloperEvaluation.ORM;
using Ambev.DeveloperEvaluation.ORM.Cache;
using Ambev.DeveloperEvaluation.ORM.MongoDb;
using Ambev.DeveloperEvaluation.ORM.Repositories;
using Ambev.DeveloperEvaluation.ORM.UnitOfWork;
using Microsoft.AspNetCore.Builder;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Ambev.DeveloperEvaluation.IoC.ModuleInitializers;

public class InfrastructureModuleInitializer : IModuleInitializer
{
    public void Initialize(WebApplicationBuilder builder)
    {
        builder.Services.Configure<MongoDbOptions>(
            builder.Configuration.GetSection(MongoDbOptions.SectionName));
        builder.Services.Configure<CacheOptions>(
            builder.Configuration.GetSection(CacheOptions.SectionName));

        builder.Services.AddScoped<DbContext>(provider => provider.GetRequiredService<DefaultContext>());
        builder.Services.AddScoped<IUnitOfWork, UnitOfWork>();
        builder.Services.AddSingleton<ICacheService>(provider =>
        {
            var configuration = provider.GetRequiredService<IConfiguration>();
            var enabled = configuration.GetValue<bool?>("Cache:Enabled") ?? true;
            var connectionString = configuration["Cache:ConnectionString"];

            return enabled && !string.IsNullOrWhiteSpace(connectionString)
                ? provider.GetRequiredService<RedisCacheService>()
                : provider.GetRequiredService<NullCacheService>();
        });
        builder.Services.AddSingleton<RedisCacheService>();
        builder.Services.AddSingleton<NullCacheService>();
        builder.Services.AddScoped<SaleRepository>();
        builder.Services.AddScoped<MongoSaleRepository>();
        builder.Services.AddScoped<UserRepository>();
        builder.Services.AddScoped<MongoUserRepository>();
        builder.Services.AddScoped<ISaleRepository>(provider =>
        {
            var configuration = provider.GetRequiredService<IConfiguration>();
            var databaseProvider = configuration["Database:Provider"] ?? "PostgreSql";

            return databaseProvider.Equals("MongoDb", StringComparison.OrdinalIgnoreCase)
                ? provider.GetRequiredService<MongoSaleRepository>()
                : provider.GetRequiredService<SaleRepository>();
        });
        builder.Services.AddScoped<IUserRepository>(provider =>
        {
            var configuration = provider.GetRequiredService<IConfiguration>();
            var databaseProvider = configuration["Database:Provider"] ?? "PostgreSql";

            return databaseProvider.Equals("MongoDb", StringComparison.OrdinalIgnoreCase)
                ? provider.GetRequiredService<MongoUserRepository>()
                : provider.GetRequiredService<UserRepository>();
        });
    }
}
