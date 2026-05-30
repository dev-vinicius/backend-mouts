using Ambev.DeveloperEvaluation.Domain.Events;
using MediatR;

namespace Ambev.DeveloperEvaluation.Application.Sales.EventHandlers;

public class SaleCancelledEventHandler : INotificationHandler<SaleCancelledEvent>
{
    public Task Handle(SaleCancelledEvent notification, CancellationToken cancellationToken)
    {
        Console.WriteLine(
            $"SaleCancelled | SaleId: {notification.Sale.Id} | SaleNumber: {notification.Sale.SaleNumber}");

        return Task.CompletedTask;
    }
}
