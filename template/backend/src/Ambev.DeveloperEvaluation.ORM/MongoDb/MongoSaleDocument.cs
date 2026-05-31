using Ambev.DeveloperEvaluation.Domain.Entities;
using MongoDB.Bson.Serialization.Attributes;

namespace Ambev.DeveloperEvaluation.ORM.MongoDb;

public class MongoSaleDocument
{
    [BsonId]
    public Guid Id { get; set; }
    public string SaleNumber { get; set; } = string.Empty;
    public DateTime SaleDate { get; set; }
    public Guid CustomerId { get; set; }
    public string CustomerName { get; set; } = string.Empty;
    public Guid BranchId { get; set; }
    public string BranchName { get; set; } = string.Empty;
    public decimal TotalAmount { get; set; }
    public bool IsCancelled { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }
    public List<MongoSaleItemDocument> Items { get; set; } = [];

    public static MongoSaleDocument FromEntity(Sale sale)
    {
        return new MongoSaleDocument
        {
            Id = sale.Id,
            SaleNumber = sale.SaleNumber,
            SaleDate = sale.SaleDate,
            CustomerId = sale.CustomerId,
            CustomerName = sale.CustomerName,
            BranchId = sale.BranchId,
            BranchName = sale.BranchName,
            TotalAmount = sale.TotalAmount,
            IsCancelled = sale.IsCancelled,
            CreatedAt = sale.CreatedAt,
            UpdatedAt = sale.UpdatedAt,
            Items = sale.Items.Select(MongoSaleItemDocument.FromEntity).ToList()
        };
    }

    public Sale ToEntity()
    {
        var sale = new Sale(SaleNumber, SaleDate, CustomerId, CustomerName, BranchId, BranchName)
        {
            Id = Id
        };

        foreach (var item in Items)
        {
            var saleItem = sale.AddItem(item.ProductId, item.ProductName, item.Quantity, item.UnitPrice);
            saleItem.Id = item.Id;

            if (item.IsCancelled)
            {
                sale.CancelItem(saleItem.Id);
            }
        }

        if (IsCancelled)
        {
            sale.Cancel();
        }

        return sale;
    }
}

public class MongoSaleItemDocument
{
    public Guid Id { get; set; }
    public Guid SaleId { get; set; }
    public Guid ProductId { get; set; }
    public string ProductName { get; set; } = string.Empty;
    public int Quantity { get; set; }
    public decimal UnitPrice { get; set; }
    public decimal DiscountPercentage { get; set; }
    public decimal DiscountAmount { get; set; }
    public decimal TotalAmount { get; set; }
    public bool IsCancelled { get; set; }

    public static MongoSaleItemDocument FromEntity(SaleItem item)
    {
        return new MongoSaleItemDocument
        {
            Id = item.Id,
            SaleId = item.SaleId,
            ProductId = item.ProductId,
            ProductName = item.ProductName,
            Quantity = item.Quantity,
            UnitPrice = item.UnitPrice,
            DiscountPercentage = item.DiscountPercentage,
            DiscountAmount = item.DiscountAmount,
            TotalAmount = item.TotalAmount,
            IsCancelled = item.IsCancelled
        };
    }
}
