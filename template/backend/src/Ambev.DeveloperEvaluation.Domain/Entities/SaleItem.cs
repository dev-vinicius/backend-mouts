using Ambev.DeveloperEvaluation.Common.Validation;
using Ambev.DeveloperEvaluation.Domain.Common;
using Ambev.DeveloperEvaluation.Domain.Validation;

namespace Ambev.DeveloperEvaluation.Domain.Entities;

/// <summary>
/// Represents a sale item contained within a sale aggregate.
/// </summary>
public class SaleItem : BaseEntity
{
    /// <summary>
    /// Gets the identifier of the parent sale aggregate.
    /// </summary>
    public Guid SaleId { get; private set; }

    /// <summary>
    /// Gets the external identity of the sold product.
    /// </summary>
    public Guid ProductId { get; private set; }

    /// <summary>
    /// Gets the denormalized product name stored in the sale item.
    /// Must not be null, empty, or whitespace.
    /// </summary>
    public string ProductName { get; private set; } = string.Empty;

    /// <summary>
    /// Gets the quantity sold for the product.
    /// Must be greater than zero and cannot exceed twenty identical items.
    /// </summary>
    public int Quantity { get; private set; }

    /// <summary>
    /// Gets the unit price charged for the product.
    /// Must be greater than zero.
    /// </summary>
    public decimal UnitPrice { get; private set; }

    /// <summary>
    /// Gets the discount percentage applied to the item based on quantity tiers.
    /// </summary>
    public decimal DiscountPercentage { get; private set; }

    /// <summary>
    /// Gets the discount monetary amount applied to the item.
    /// </summary>
    public decimal DiscountAmount { get; private set; }

    /// <summary>
    /// Gets the final item total after discount is applied.
    /// </summary>
    public decimal TotalAmount { get; private set; }

    /// <summary>
    /// Gets a value indicating whether the item has been cancelled.
    /// Cancelled items cannot be changed and contribute zero to the sale total.
    /// </summary>
    public bool IsCancelled { get; private set; }

    private SaleItem()
    {
    }

    public SaleItem(Guid saleId, Guid productId, string productName, int quantity, decimal unitPrice)
    {
        Id = Guid.NewGuid();
        SaleId = saleId;
        ProductId = productId;
        ProductName = ValidateProductName(productName);

        Update(quantity, unitPrice);
    }

    /// <summary>
    /// Update the item Quantity and UnitPrice and recalculate the total
    /// </summary>
    /// <param name="quantity"></param>
    /// <param name="unitPrice"></param>
    public void Update(int quantity, decimal unitPrice)
    {
        EnsureNotCancelled();

        Quantity = ValidateQuantity(quantity);
        UnitPrice = ValidateUnitPrice(unitPrice);

        RecalculateTotals();
    }

    /// <summary>
    /// Updates the product identity and pricing data for the item.
    /// </summary>
    public void UpdateDetails(Guid productId, string productName, int quantity, decimal unitPrice)
    {
        EnsureNotCancelled();

        ProductId = productId;
        ProductName = ValidateProductName(productName);
        Quantity = ValidateQuantity(quantity);
        UnitPrice = ValidateUnitPrice(unitPrice);

        RecalculateTotals();
    }

    /// <summary>
    /// Cancel the item from the sale and updates the DiscountPercentage, DiscountAmount and TotalAmount.
    /// </summary>
    public void Cancel()
    {
        if (IsCancelled)
        {
            return;
        }

        IsCancelled = true;
        DiscountPercentage = 0;
        DiscountAmount = 0;
        TotalAmount = 0;
    }

    /// <summary>
    /// Performs validation of the sale item entity using the SaleItemValidator rules.
    /// </summary>
    /// <returns>
    /// A <see cref="ValidationResultDetail"/> containing the validation outcome and errors.
    /// </returns>
    public ValidationResultDetail Validate()
    {
        var validator = new SaleItemValidator();
        var result = validator.Validate(this);
        return new ValidationResultDetail
        {
            IsValid = result.IsValid,
            Errors = result.Errors.Select(o => (ValidationErrorDetail)o)
        };
    }

    /// <summary>
    /// Recalculates the DiscountPercentage, DiscountAmount and TotalAmount for the item
    /// </summary>
    private void RecalculateTotals()
    {
        DiscountPercentage = CalculateDiscountPercentage(Quantity);
        var grossAmount = Quantity * UnitPrice;
        DiscountAmount = decimal.Round(grossAmount * DiscountPercentage, 2, MidpointRounding.AwayFromZero);
        TotalAmount = grossAmount - DiscountAmount;
    }

    /// <summary>
    /// Calculate the DiscountPercentage for the item based on its quantity
    /// </summary>
    /// <param name="quantity">The quantity of items</param>
    /// <returns></returns>
    /// <exception cref="DomainException">Throws exception if the quantity are above 20 items</exception>
    private static decimal CalculateDiscountPercentage(int quantity)
    {
        if (quantity > 20)
        {
            throw new DomainException("It's not possible to sell above 20 identical items.");
        }

        if (quantity >= 10)
        {
            return 0.20m;
        }

        if (quantity >= 4)
        {
            return 0.10m;
        }

        return 0m;
    }

    /// <summary>
    /// Validates if the quantity was provided
    /// </summary>
    /// <param name="quantity">The quantity of the item</param>
    /// <returns>The same quantity</returns>
    /// <exception cref="DomainException">Throws exception if not</exception>
    private static int ValidateQuantity(int quantity)
    {
        if (quantity <= 0)
        {
            throw new DomainException("Item quantity must be greater than zero.");
        }

        return quantity;
    }

    /// <summary>
    /// Validates if the unit price was provided
    /// </summary>
    /// <param name="unitPrice">The unit price of the item</param>
    /// <returns>The same unit price</returns>
    /// <exception cref="DomainException">Throws exception if not</exception>
    private static decimal ValidateUnitPrice(decimal unitPrice)
    {
        if (unitPrice <= 0)
        {
            throw new DomainException("Item unit price must be greater than zero.");
        }

        return unitPrice;
    }

    /// <summary>
    /// Validates if the product name was provided
    /// </summary>
    /// <param name="productName">The name of the product</param>
    /// <returns></returns>
    /// <exception cref="DomainException">Throws exception if not</exception>
    private static string ValidateProductName(string productName)
    {
        if (string.IsNullOrWhiteSpace(productName))
        {
            throw new DomainException("Product name is required.");
        }

        return productName.Trim();
    }

    /// <summary>
    /// Grants that the item was not canceled
    /// </summary>
    /// <exception cref="DomainException">Throws exception if the item was canceled</exception>
    private void EnsureNotCancelled()
    {
        if (IsCancelled)
        {
            throw new DomainException("Cancelled items cannot be changed.");
        }
    }
}
