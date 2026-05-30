using Ambev.DeveloperEvaluation.Domain.Entities;
using MediatR;

namespace Ambev.DeveloperEvaluation.Domain.Events;

public class ItemCancelledEvent : INotification
{
    public Guid SaleId { get; }
    public SaleItem Item { get; }

    public ItemCancelledEvent(Guid saleId, SaleItem item)
    {
        SaleId = saleId;
        Item = item;
    }
}
