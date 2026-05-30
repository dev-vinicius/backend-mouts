using Ambev.DeveloperEvaluation.Domain.Events;
using MediatR;

namespace Ambev.DeveloperEvaluation.Application.Sales.EventHandlers;

public class SaleModifiedEventHandler : INotificationHandler<SaleModifiedEvent>
{
    public Task Handle(SaleModifiedEvent notification, CancellationToken cancellationToken)
    {
        Console.WriteLine(
            $"SaleModified | SaleId: {notification.Sale.Id} | SaleNumber: {notification.Sale.SaleNumber} | Total: {notification.Sale.TotalAmount}");

        return Task.CompletedTask;
    }
}
