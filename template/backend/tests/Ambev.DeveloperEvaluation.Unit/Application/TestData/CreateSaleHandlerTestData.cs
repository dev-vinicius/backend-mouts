using Ambev.DeveloperEvaluation.Application.Sales.CreateSale;
using Ambev.DeveloperEvaluation.Application.Sales.UpdateSale;
using Ambev.DeveloperEvaluation.Domain.Entities;
using Bogus;

namespace Ambev.DeveloperEvaluation.Unit.Application;

public static class CreateSaleHandlerTestData
{
    private static readonly Faker<CreateSaleItemCommand> CreateItemFaker = new Faker<CreateSaleItemCommand>()
        .RuleFor(x => x.ProductId, f => f.Random.Guid())
        .RuleFor(x => x.ProductName, f => f.Commerce.ProductName())
        .RuleFor(x => x.Quantity, f => f.PickRandom(2, 4, 10))
        .RuleFor(x => x.UnitPrice, f => decimal.Parse(f.Commerce.Price(10, 100)));

    private static readonly Faker<CreateSaleCommand> CreateSaleFaker = new Faker<CreateSaleCommand>()
        .RuleFor(x => x.SaleNumber, f => $"SALE-{f.Random.Number(1000, 9999)}")
        .RuleFor(x => x.SaleDate, f => f.Date.Recent().ToUniversalTime())
        .RuleFor(x => x.CustomerId, f => f.Random.Guid())
        .RuleFor(x => x.CustomerName, f => f.Person.FullName)
        .RuleFor(x => x.BranchId, f => f.Random.Guid())
        .RuleFor(x => x.BranchName, f => $"Branch {f.Address.City()}")
        .RuleFor(x => x.Items, f => CreateItemFaker.Generate(2));

    public static CreateSaleCommand GenerateValidCommand()
    {
        return CreateSaleFaker.Generate();
    }

    public static Sale GenerateSale()
    {
        return GenerateSaleFromCommand(GenerateValidCommand());
    }

    public static Sale GenerateSaleFromCommand(CreateSaleCommand command)
    {
        var sale = new Sale(
            command.SaleNumber,
            command.SaleDate,
            command.CustomerId,
            command.CustomerName,
            command.BranchId,
            command.BranchName);

        foreach (var item in command.Items)
        {
            sale.AddItem(item.ProductId, item.ProductName, item.Quantity, item.UnitPrice);
        }

        return sale;
    }

    public static UpdateSaleCommand GenerateUpdateCommand(Guid saleId)
    {
        var createCommand = GenerateValidCommand();
        return new UpdateSaleCommand
        {
            Id = saleId,
            SaleNumber = createCommand.SaleNumber,
            SaleDate = createCommand.SaleDate,
            CustomerId = createCommand.CustomerId,
            CustomerName = createCommand.CustomerName,
            BranchId = createCommand.BranchId,
            BranchName = createCommand.BranchName,
            Items = createCommand.Items.Select(item => new UpdateSaleItemCommand
            {
                ProductId = item.ProductId,
                ProductName = item.ProductName,
                Quantity = item.Quantity,
                UnitPrice = item.UnitPrice
            }).ToList()
        };
    }

    public static UpdateSaleCommand GenerateUpdateCommandFromSale(Sale sale)
    {
        return new UpdateSaleCommand
        {
            Id = sale.Id,
            SaleNumber = sale.SaleNumber,
            SaleDate = sale.SaleDate,
            CustomerId = sale.CustomerId,
            CustomerName = sale.CustomerName,
            BranchId = sale.BranchId,
            BranchName = sale.BranchName,
            Items = sale.Items.Select(item => new UpdateSaleItemCommand
            {
                Id = item.Id,
                ProductId = item.ProductId,
                ProductName = item.ProductName,
                Quantity = item.Quantity == 2 ? 4 : item.Quantity,
                UnitPrice = item.UnitPrice + 1
            }).ToList()
        };
    }
}
