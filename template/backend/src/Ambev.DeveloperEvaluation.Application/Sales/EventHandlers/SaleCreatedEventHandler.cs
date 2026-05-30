using Ambev.DeveloperEvaluation.Domain.Events;
using MediatR;

namespace Ambev.DeveloperEvaluation.Application.Sales.EventHandlers;

public class SaleCreatedEventHandler : INotificationHandler<SaleCreatedEvent>
{
    public Task Handle(SaleCreatedEvent notification, CancellationToken cancellationToken)
    {
        Console.WriteLine(
            $"SaleCreated | SaleId: {notification.Sale.Id} | SaleNumber: {notification.Sale.SaleNumber} | Total: {notification.Sale.TotalAmount}");

        return Task.CompletedTask;
    }
}
