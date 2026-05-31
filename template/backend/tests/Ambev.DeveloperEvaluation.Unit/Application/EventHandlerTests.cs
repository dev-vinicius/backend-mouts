using Ambev.DeveloperEvaluation.Application.Sales.EventHandlers;
using Ambev.DeveloperEvaluation.Domain.Events;
using Microsoft.Extensions.Logging;
using NSubstitute;
using Xunit;

namespace Ambev.DeveloperEvaluation.Unit.Application;

public class EventHandlerTests
{
    [Fact(DisplayName = "Given sale created event when handling then logs information")]
    public async Task SaleCreatedEventHandler_LogsInformation()
    {
        var sale = CreateSaleHandlerTestData.GenerateSale();
        var logger = Substitute.For<ILogger<SaleCreatedEventHandler>>();

        await new SaleCreatedEventHandler(logger).Handle(new SaleCreatedEvent(sale), CancellationToken.None);

        logger.ReceivedInformationLog("SaleCreated");
    }

    [Fact(DisplayName = "Given sale modified event when handling then logs information")]
    public async Task SaleModifiedEventHandler_LogsInformation()
    {
        var sale = CreateSaleHandlerTestData.GenerateSale();
        var logger = Substitute.For<ILogger<SaleModifiedEventHandler>>();

        await new SaleModifiedEventHandler(logger).Handle(new SaleModifiedEvent(sale), CancellationToken.None);

        logger.ReceivedInformationLog("SaleModified");
    }

    [Fact(DisplayName = "Given sale cancelled event when handling then logs information")]
    public async Task SaleCancelledEventHandler_LogsInformation()
    {
        var sale = CreateSaleHandlerTestData.GenerateSale();
        var logger = Substitute.For<ILogger<SaleCancelledEventHandler>>();

        await new SaleCancelledEventHandler(logger).Handle(new SaleCancelledEvent(sale), CancellationToken.None);

        logger.ReceivedInformationLog("SaleCancelled");
    }

    [Fact(DisplayName = "Given item cancelled event when handling then logs information")]
    public async Task ItemCancelledEventHandler_LogsInformation()
    {
        var sale = CreateSaleHandlerTestData.GenerateSale();
        var item = sale.Items.First();
        var logger = Substitute.For<ILogger<ItemCancelledEventHandler>>();

        await new ItemCancelledEventHandler(logger).Handle(new ItemCancelledEvent(sale.Id, item), CancellationToken.None);

        logger.ReceivedInformationLog("ItemCancelled");
    }
}

internal static class LoggerSubstituteAssertions
{
    public static void ReceivedInformationLog<T>(this ILogger<T> logger, string expectedMessage)
    {
        logger.Received(1).Log(
            LogLevel.Information,
            Arg.Any<EventId>(),
            Arg.Is<object>(value => value.ToString()!.Contains(expectedMessage)),
            Arg.Any<Exception>(),
            Arg.Any<Func<object, Exception?, string>>());
    }
}
