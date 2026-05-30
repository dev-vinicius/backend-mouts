using Ambev.DeveloperEvaluation.Domain.Events;
using MediatR;

namespace Ambev.DeveloperEvaluation.Application.Sales.EventHandlers;

public class ItemCancelledEventHandler : INotificationHandler<ItemCancelledEvent>
{
    public Task Handle(ItemCancelledEvent notification, CancellationToken cancellationToken)
    {
        Console.WriteLine(
            $"ItemCancelled | SaleId: {notification.SaleId} | ItemId: {notification.Item.Id} | ProductId: {notification.Item.ProductId}");

        return Task.CompletedTask;
    }
}
