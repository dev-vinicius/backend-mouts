using Ambev.DeveloperEvaluation.Domain.Entities;
using FluentAssertions;
using Xunit;

namespace Ambev.DeveloperEvaluation.Unit.Domain.Entities;

public class SaleTests
{
    [Fact(DisplayName = "Given quantity below four when adding item then no discount is applied")]
    public void AddItem_QuantityBelowFour_AppliesNoDiscount()
    {
        var sale = CreateSale();

        var item = sale.AddItem(Guid.NewGuid(), "Product A", 3, 10m);

        item.DiscountPercentage.Should().Be(0m);
        item.DiscountAmount.Should().Be(0m);
        item.TotalAmount.Should().Be(30m);
        sale.TotalAmount.Should().Be(30m);
    }

    [Fact(DisplayName = "Given quantity between four and nine when adding item then ten percent discount is applied")]
    public void AddItem_QuantityBetweenFourAndNine_AppliesTenPercentDiscount()
    {
        var sale = CreateSale();

        var item = sale.AddItem(Guid.NewGuid(), "Product A", 4, 10m);

        item.DiscountPercentage.Should().Be(0.10m);
        item.DiscountAmount.Should().Be(4m);
        item.TotalAmount.Should().Be(36m);
        sale.TotalAmount.Should().Be(36m);
    }

    [Fact(DisplayName = "Given quantity between ten and twenty when adding item then twenty percent discount is applied")]
    public void AddItem_QuantityBetweenTenAndTwenty_AppliesTwentyPercentDiscount()
    {
        var sale = CreateSale();

        var item = sale.AddItem(Guid.NewGuid(), "Product A", 10, 10m);

        item.DiscountPercentage.Should().Be(0.20m);
        item.DiscountAmount.Should().Be(20m);
        item.TotalAmount.Should().Be(80m);
        sale.TotalAmount.Should().Be(80m);
    }

    [Fact(DisplayName = "Given quantity above twenty when adding item then domain exception is thrown")]
    public void AddItem_QuantityAboveTwenty_ThrowsDomainException()
    {
        var sale = CreateSale();

        var act = () => sale.AddItem(Guid.NewGuid(), "Product A", 21, 10m);

        act.Should().Throw<DomainException>();
    }

    [Fact(DisplayName = "Given active item when cancelled then sale total is recalculated")]
    public void CancelItem_ExistingItem_RecalculatesSaleTotal()
    {
        var sale = CreateSale();
        var firstItem = sale.AddItem(Guid.NewGuid(), "Product A", 10, 10m);
        sale.AddItem(Guid.NewGuid(), "Product B", 2, 10m);

        sale.CancelItem(firstItem.Id);

        firstItem.IsCancelled.Should().BeTrue();
        sale.TotalAmount.Should().Be(20m);
    }

    [Fact(DisplayName = "Given active sale when cancelled then all items are cancelled and total becomes zero")]
    public void Cancel_ActiveSale_CancelsItemsAndZeroesTotal()
    {
        var sale = CreateSale();
        sale.AddItem(Guid.NewGuid(), "Product A", 10, 10m);
        sale.AddItem(Guid.NewGuid(), "Product B", 2, 10m);

        sale.Cancel();

        sale.IsCancelled.Should().BeTrue();
        sale.TotalAmount.Should().Be(0m);
        sale.Items.Should().OnlyContain(item => item.IsCancelled);
    }

    [Fact(DisplayName = "Given valid sale when validated then result is valid")]
    public void Validate_ValidSale_ReturnsValidResult()
    {
        var sale = CreateSale();
        sale.AddItem(Guid.NewGuid(), "Product A", 4, 10m);

        var result = sale.Validate();

        result.IsValid.Should().BeTrue();
        result.Errors.Should().BeEmpty();
    }

    private static Sale CreateSale()
    {
        return new Sale(
            saleNumber: "SALE-0001",
            saleDate: DateTime.UtcNow,
            customerId: Guid.NewGuid(),
            customerName: "Customer A",
            branchId: Guid.NewGuid(),
            branchName: "Branch A");
    }
}
