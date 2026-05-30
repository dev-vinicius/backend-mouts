using Ambev.DeveloperEvaluation.Application.Sales.EventHandlers;
using Ambev.DeveloperEvaluation.Domain.Events;
using FluentAssertions;
using Xunit;

namespace Ambev.DeveloperEvaluation.Unit.Application;

public class EventHandlerTests
{
    [Fact(DisplayName = "Given sale created event when handling then writes log to console")]
    public async Task SaleCreatedEventHandler_WritesConsoleLog()
    {
        var sale = CreateSaleHandlerTestData.GenerateSale();

        var output = await CaptureConsoleAsync(() =>
            new SaleCreatedEventHandler().Handle(new SaleCreatedEvent(sale), CancellationToken.None));

        output.Should().Contain("SaleCreated");
        output.Should().Contain(sale.SaleNumber);
    }

    [Fact(DisplayName = "Given sale modified event when handling then writes log to console")]
    public async Task SaleModifiedEventHandler_WritesConsoleLog()
    {
        var sale = CreateSaleHandlerTestData.GenerateSale();

        var output = await CaptureConsoleAsync(() =>
            new SaleModifiedEventHandler().Handle(new SaleModifiedEvent(sale), CancellationToken.None));

        output.Should().Contain("SaleModified");
        output.Should().Contain(sale.SaleNumber);
    }

    [Fact(DisplayName = "Given sale cancelled event when handling then writes log to console")]
    public async Task SaleCancelledEventHandler_WritesConsoleLog()
    {
        var sale = CreateSaleHandlerTestData.GenerateSale();

        var output = await CaptureConsoleAsync(() =>
            new SaleCancelledEventHandler().Handle(new SaleCancelledEvent(sale), CancellationToken.None));

        output.Should().Contain("SaleCancelled");
        output.Should().Contain(sale.SaleNumber);
    }

    [Fact(DisplayName = "Given item cancelled event when handling then writes log to console")]
    public async Task ItemCancelledEventHandler_WritesConsoleLog()
    {
        var sale = CreateSaleHandlerTestData.GenerateSale();
        var item = sale.Items.First();

        var output = await CaptureConsoleAsync(() =>
            new ItemCancelledEventHandler().Handle(new ItemCancelledEvent(sale.Id, item), CancellationToken.None));

        output.Should().Contain("ItemCancelled");
        output.Should().Contain(item.Id.ToString());
    }

    private static async Task<string> CaptureConsoleAsync(Func<Task> action)
    {
        var original = Console.Out;
        using var writer = new StringWriter();

        try
        {
            Console.SetOut(writer);
            await action();
            return writer.ToString();
        }
        finally
        {
            Console.SetOut(original);
        }
    }
}
