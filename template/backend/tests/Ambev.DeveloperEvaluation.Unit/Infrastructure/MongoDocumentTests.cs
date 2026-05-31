using Ambev.DeveloperEvaluation.Domain.Entities;
using Ambev.DeveloperEvaluation.Domain.Enums;
using Ambev.DeveloperEvaluation.ORM.MongoDb;
using FluentAssertions;
using Xunit;

namespace Ambev.DeveloperEvaluation.Unit.Infrastructure;

public class MongoDocumentTests
{
    [Fact(DisplayName = "Given user entity when mapping to Mongo document then copies all persisted fields")]
    public void MongoUserDocument_FromEntity_CopiesFields()
    {
        var user = new User
        {
            Id = Guid.NewGuid(),
            Username = "Test User",
            Email = "test.user@email.com",
            Phone = "(11) 99999-9999",
            Password = "hashed-password",
            Role = UserRole.Admin,
            Status = UserStatus.Active,
            CreatedAt = DateTime.UtcNow.AddDays(-1),
            UpdatedAt = DateTime.UtcNow
        };

        var document = MongoUserDocument.FromEntity(user);

        document.Should().BeEquivalentTo(user);
    }

    [Fact(DisplayName = "Given user Mongo document when mapping to entity then copies all persisted fields")]
    public void MongoUserDocument_ToEntity_CopiesFields()
    {
        var document = new MongoUserDocument
        {
            Id = Guid.NewGuid(),
            Username = "Test User",
            Email = "test.user@email.com",
            Phone = "(11) 99999-9999",
            Password = "hashed-password",
            Role = UserRole.Customer,
            Status = UserStatus.Suspended,
            CreatedAt = DateTime.UtcNow.AddDays(-2),
            UpdatedAt = DateTime.UtcNow.AddDays(-1)
        };

        var entity = document.ToEntity();

        entity.Should().BeEquivalentTo(document);
    }

    [Fact(DisplayName = "Given sale entity when mapping to Mongo document then copies sale and item fields")]
    public void MongoSaleDocument_FromEntity_CopiesFields()
    {
        var sale = CreateSale();
        var cancelledItem = sale.AddItem(Guid.NewGuid(), "Cancelled Product", 1, 10);
        sale.CancelItem(cancelledItem.Id);

        var document = MongoSaleDocument.FromEntity(sale);

        document.Id.Should().Be(sale.Id);
        document.SaleNumber.Should().Be(sale.SaleNumber);
        document.CustomerId.Should().Be(sale.CustomerId);
        document.CustomerName.Should().Be(sale.CustomerName);
        document.BranchId.Should().Be(sale.BranchId);
        document.BranchName.Should().Be(sale.BranchName);
        document.TotalAmount.Should().Be(sale.TotalAmount);
        document.Items.Should().HaveCount(sale.Items.Count);
        document.Items.Should().Contain(x => x.Id == cancelledItem.Id && x.IsCancelled);
    }

    [Fact(DisplayName = "Given sale Mongo document when mapping to entity then restores active and cancelled items")]
    public void MongoSaleDocument_ToEntity_RestoresSaleItems()
    {
        var source = MongoSaleDocument.FromEntity(CreateSale());
        source.Items.Add(new MongoSaleItemDocument
        {
            Id = Guid.NewGuid(),
            SaleId = source.Id,
            ProductId = Guid.NewGuid(),
            ProductName = "Cancelled Product",
            Quantity = 2,
            UnitPrice = 25,
            IsCancelled = true
        });

        var entity = source.ToEntity();

        entity.Id.Should().Be(source.Id);
        entity.SaleNumber.Should().Be(source.SaleNumber);
        entity.Items.Should().HaveCount(source.Items.Count);
        entity.Items.Should().Contain(x => x.IsCancelled);
        entity.TotalAmount.Should().Be(entity.Items.Where(x => !x.IsCancelled).Sum(x => x.TotalAmount));
    }

    [Fact(DisplayName = "Given default Mongo options then collection names are configured")]
    public void MongoDbOptions_DefaultsCollectionNames()
    {
        var options = new MongoDbOptions();

        options.SalesCollectionName.Should().Be("sales");
        options.UsersCollectionName.Should().Be("users");
    }

    private static Sale CreateSale()
    {
        var sale = new Sale(
            "S-001",
            DateTime.UtcNow,
            Guid.NewGuid(),
            "Customer Name",
            Guid.NewGuid(),
            "Branch Name");

        sale.AddItem(Guid.NewGuid(), "Product One", 4, 10);
        sale.AddItem(Guid.NewGuid(), "Product Two", 10, 5);

        return sale;
    }
}
