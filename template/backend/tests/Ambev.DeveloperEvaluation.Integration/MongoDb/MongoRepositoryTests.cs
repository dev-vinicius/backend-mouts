using Ambev.DeveloperEvaluation.Integration.Support;
using Ambev.DeveloperEvaluation.ORM.MongoDb;
using Ambev.DeveloperEvaluation.ORM.Repositories;
using Microsoft.Extensions.Options;
using MongoDB.Driver;
using Xunit;

namespace Ambev.DeveloperEvaluation.Integration.MongoDb;

public class MongoRepositoryTests
{
    [Fact(DisplayName = "Given MongoDB is available when using user repository then persists and removes user")]
    public async Task MongoUserRepository_PersistsAndRemovesUser()
    {
        var options = CreateOptions();
        if (!await CanConnectAsync(options.Value.ConnectionString))
        {
            return;
        }

        var repository = new MongoUserRepository(options);
        var user = IntegrationTestData.CreateUser("mongo-user");

        try
        {
            await repository.CreateAsync(user);

            var byId = await repository.GetByIdAsync(user.Id);
            var byEmail = await repository.GetByEmailAsync(user.Email);

            Assert.NotNull(byId);
            Assert.NotNull(byEmail);
            Assert.Equal(user.Email, byEmail!.Email);

            Assert.True(await repository.DeleteAsync(user.Id));
            Assert.Null(await repository.GetByIdAsync(user.Id));
        }
        finally
        {
            await repository.DeleteAsync(user.Id);
        }
    }

    [Fact(DisplayName = "Given MongoDB is available when using sale repository then supports search and delete")]
    public async Task MongoSaleRepository_SearchesAndDeletesSale()
    {
        var options = CreateOptions();
        if (!await CanConnectAsync(options.Value.ConnectionString))
        {
            return;
        }

        var repository = new MongoSaleRepository(options);
        var sale = IntegrationTestData.CreateSale("MONGO-SALE");

        try
        {
            await repository.CreateAsync(sale);

            var byId = await repository.GetByIdAsync(sale.Id);
            var byNumber = await repository.GetBySaleNumberAsync(sale.SaleNumber);
            var (sales, totalCount) = await repository.SearchAsync(
                1,
                10,
                sale.SaleNumber,
                "Integration Customer",
                "Integration Branch",
                false,
                "number",
                false);

            Assert.NotNull(byId);
            Assert.NotNull(byNumber);
            Assert.True(totalCount >= 1);
            Assert.Contains(sales, x => x.Id == sale.Id);

            Assert.True(await repository.DeleteAsync(sale.Id));
            Assert.Null(await repository.GetByIdAsync(sale.Id));
        }
        finally
        {
            await repository.DeleteAsync(sale.Id);
        }
    }

    private static IOptions<MongoDbOptions> CreateOptions()
    {
        return Options.Create(new MongoDbOptions
        {
            ConnectionString = IntegrationTestConfiguration.GetMongoConnectionString(),
            DatabaseName = "developer_evaluation_integration_tests",
            SalesCollectionName = "sales",
            UsersCollectionName = "users"
        });
    }

    private static async Task<bool> CanConnectAsync(string connectionString)
    {
        try
        {
            using var timeout = new CancellationTokenSource(TimeSpan.FromSeconds(3));
            var client = new MongoClient(connectionString);
            await client.GetDatabase("admin").RunCommandAsync<object>("{ ping: 1 }", cancellationToken: timeout.Token);
            return true;
        }
        catch
        {
            return false;
        }
    }
}
