using Ambev.DeveloperEvaluation.Domain.Entities;

namespace Ambev.DeveloperEvaluation.Domain.Events;

public class ItemCancelledEvent
{
    public Guid SaleId { get; }
    public SaleItem Item { get; }

    public ItemCancelledEvent(Guid saleId, SaleItem item)
    {
        SaleId = saleId;
        Item = item;
    }
}
