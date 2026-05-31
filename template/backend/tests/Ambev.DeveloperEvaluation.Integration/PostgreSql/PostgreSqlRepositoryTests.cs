using Ambev.DeveloperEvaluation.Integration.Support;
using Ambev.DeveloperEvaluation.ORM;
using Ambev.DeveloperEvaluation.ORM.Repositories;
using Ambev.DeveloperEvaluation.ORM.UnitOfWork;
using Microsoft.EntityFrameworkCore;
using Xunit;

namespace Ambev.DeveloperEvaluation.Integration.PostgreSql;

public class PostgreSqlRepositoryTests
{
    [Fact(DisplayName = "Given PostgreSQL is available when using user repository then persists and removes user")]
    public async Task UserRepository_PersistsAndRemovesUser()
    {
        await using var context = CreateContext();
        if (!await CanConnectAsync(context))
        {
            return;
        }

        await context.Database.MigrateAsync();
        var repository = new UserRepository(context);
        var unitOfWork = new UnitOfWork(context);
        var user = IntegrationTestData.CreateUser("postgres-user");

        try
        {
            await repository.CreateAsync(user);
            var affectedRows = await unitOfWork.CommitAsync();

            var byId = await repository.GetByIdAsync(user.Id);
            var byEmail = await repository.GetByEmailAsync(user.Email);

            Assert.True(affectedRows > 0);
            Assert.NotNull(byId);
            Assert.NotNull(byEmail);
            Assert.Equal(user.Email, byEmail!.Email);

            Assert.True(await repository.DeleteAsync(user.Id));
            Assert.True(await unitOfWork.CommitAsync() > 0);
            Assert.Null(await repository.GetByIdAsync(user.Id));
        }
        finally
        {
            var existing = await context.Users.FirstOrDefaultAsync(x => x.Id == user.Id);
            if (existing is not null)
            {
                context.Users.Remove(existing);
                await context.SaveChangesAsync();
            }
        }
    }

    [Fact(DisplayName = "Given PostgreSQL is available when using sale repository then supports search and delete")]
    public async Task SaleRepository_SearchesAndDeletesSale()
    {
        await using var context = CreateContext();
        if (!await CanConnectAsync(context))
        {
            return;
        }

        await context.Database.MigrateAsync();
        var repository = new SaleRepository(context);
        var unitOfWork = new UnitOfWork(context);
        var sale = IntegrationTestData.CreateSale("POSTGRES-SALE");

        try
        {
            await repository.CreateAsync(sale);
            await unitOfWork.CommitAsync();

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
            Assert.True(await unitOfWork.CommitAsync() > 0);
            Assert.Null(await repository.GetByIdAsync(sale.Id));
        }
        finally
        {
            var existing = await context.Sales.Include(x => x.Items).FirstOrDefaultAsync(x => x.Id == sale.Id);
            if (existing is not null)
            {
                context.Sales.Remove(existing);
                await context.SaveChangesAsync();
            }
        }
    }

    private static DefaultContext CreateContext()
    {
        var options = new DbContextOptionsBuilder<DefaultContext>()
            .UseNpgsql(
                IntegrationTestConfiguration.GetPostgresConnectionString(),
                builder => builder.MigrationsAssembly("Ambev.DeveloperEvaluation.ORM"))
            .Options;

        return new DefaultContext(options);
    }

    private static async Task<bool> CanConnectAsync(DefaultContext context)
    {
        try
        {
            return await context.Database.CanConnectAsync();
        }
        catch
        {
            return false;
        }
    }
}
