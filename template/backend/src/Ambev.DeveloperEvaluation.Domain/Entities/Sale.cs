using Ambev.DeveloperEvaluation.Common.Validation;
using Ambev.DeveloperEvaluation.Domain.Common;
using Ambev.DeveloperEvaluation.Domain.Validation;

namespace Ambev.DeveloperEvaluation.Domain.Entities;

/// <summary>
/// Represents the sale aggregate root.
/// </summary>
public class Sale : BaseEntity
{
    private readonly List<SaleItem> _items = [];

    /// <summary>
    /// Gets the sale number used as the business identifier for the sale.
    /// Must not be null, empty, or whitespace.
    /// </summary>
    public string SaleNumber { get; private set; } = string.Empty;

    /// <summary>
    /// Gets the date and time when the sale was made.
    /// </summary>
    public DateTime SaleDate { get; private set; }

    /// <summary>
    /// Gets the external identity of the customer associated with the sale.
    /// </summary>
    public Guid CustomerId { get; private set; }

    /// <summary>
    /// Gets the denormalized customer name stored with the sale.
    /// Must not be null, empty, or whitespace.
    /// </summary>
    public string CustomerName { get; private set; } = string.Empty;

    /// <summary>
    /// Gets the external identity of the branch where the sale was made.
    /// </summary>
    public Guid BranchId { get; private set; }

    /// <summary>
    /// Gets the denormalized branch name stored with the sale.
    /// Must not be null, empty, or whitespace.
    /// </summary>
    public string BranchName { get; private set; } = string.Empty;

    /// <summary>
    /// Gets the total monetary amount of the sale considering active items and discounts.
    /// </summary>
    public decimal TotalAmount { get; private set; }

    /// <summary>
    /// Gets a value indicating whether the sale has been cancelled.
    /// Cancelled sales cannot be changed.
    /// </summary>
    public bool IsCancelled { get; private set; }

    /// <summary>
    /// Gets the date and time when the sale aggregate was created.
    /// </summary>
    public DateTime CreatedAt { get; private set; }

    /// <summary>
    /// Gets the date and time when the sale aggregate was last updated.
    /// </summary>
    public DateTime? UpdatedAt { get; private set; }

    /// <summary>
    /// Gets the collection of items contained in the sale.
    /// </summary>
    public IReadOnlyCollection<SaleItem> Items => _items;

    private Sale()
    {
    }

    public Sale(
        string saleNumber,
        DateTime saleDate,
        Guid customerId,
        string customerName,
        Guid branchId,
        string branchName)
    {
        Id = Guid.NewGuid();
        SaleNumber = ValidateRequiredText(saleNumber, "Sale number");
        SaleDate = saleDate;
        CustomerId = ValidateExternalId(customerId, "Customer");
        CustomerName = ValidateRequiredText(customerName, "Customer name");
        BranchId = ValidateExternalId(branchId, "Branch");
        BranchName = ValidateRequiredText(branchName, "Branch name");
        CreatedAt = DateTime.UtcNow;
    }

    /// <summary>
    /// Add a new item on the sale
    /// </summary>
    /// <param name="productId">The product unique identifier</param>
    /// <param name="productName">The product name</param>
    /// <param name="quantity">Quantity of itens to be added</param>
    /// <param name="unitPrice">Unit price of the item</param>
    /// <returns></returns>
    /// <exception cref="DomainException">Throws exception if the item already has been added or if the product unique identifier was not provided</exception>
    public SaleItem AddItem(Guid productId, string productName, int quantity, decimal unitPrice)
    {
        EnsureSaleIsActive();

        if (_items.Any(i => i.ProductId == productId && !i.IsCancelled))
        {
            throw new DomainException("The sale already contains an active item for this product.");
        }

        var item = new SaleItem(Id, ValidateExternalId(productId, "Product"), productName, quantity, unitPrice);
        _items.Add(item);

        Touch();
        RecalculateTotal();

        return item;
    }

    /// <summary>
    /// Updates the sale header information while preserving the items.
    /// </summary>
    public void UpdateDetails(
        string saleNumber,
        DateTime saleDate,
        Guid customerId,
        string customerName,
        Guid branchId,
        string branchName)
    {
        EnsureSaleIsActive();

        SaleNumber = ValidateRequiredText(saleNumber, "Sale number");
        SaleDate = saleDate;
        CustomerId = ValidateExternalId(customerId, "Customer");
        CustomerName = ValidateRequiredText(customerName, "Customer name");
        BranchId = ValidateExternalId(branchId, "Branch");
        BranchName = ValidateRequiredText(branchName, "Branch name");

        Touch();
    }

    /// <summary>
    /// Update quantity and unit price of an item and recalculate the total
    /// </summary>
    /// <param name="itemId">The unique identifier of the item</param>
    /// <param name="quantity">The quantity of items</param>
    /// <param name="unitPrice">The unit price of the item</param>
    public void UpdateItem(Guid itemId, int quantity, decimal unitPrice)
    {
        EnsureSaleIsActive();

        var item = GetItem(itemId);
        item.Update(quantity, unitPrice);

        Touch();
        RecalculateTotal();
    }

    /// <summary>
    /// Updates an existing sale item including product identity and pricing data. Then recalculate the total of the sale.
    /// </summary>
    /// <exception cref="DomainException">Throws exception if sale status is canceled or the product unique identifier was not provided or if the new product already was in the list</exception>
    public void UpdateItem(Guid itemId, Guid productId, string productName, int quantity, decimal unitPrice)
    {
        EnsureSaleIsActive();

        var item = GetItem(itemId);

        if (_items.Any(i => i.Id != itemId && i.ProductId == productId && !i.IsCancelled))
        {
            throw new DomainException("The sale already contains an active item for this product.");
        }

        item.UpdateDetails(ValidateExternalId(productId, "Product"), productName, quantity, unitPrice);

        Touch();
        RecalculateTotal();
    }

    /// <summary>
    /// Cancel an item from the list by the unique identifier
    /// </summary>
    /// <param name="itemId">The unique identifier of the item</param>
    public void CancelItem(Guid itemId)
    {
        EnsureSaleIsActive();

        var item = GetItem(itemId);
        item.Cancel();

        Touch();
        RecalculateTotal();
    }

    /// <summary>
    /// Remove an item from the list by the unique identifier
    /// </summary>
    /// <param name="itemId">The unique identifier of the item</param>
    public void RemoveItem(Guid itemId)
    {
        EnsureSaleIsActive();

        var item = GetItem(itemId);
        _items.Remove(item);

        Touch();
        RecalculateTotal();
    }

    /// <summary>
    /// Cancel the sale and its items and recalculate the total
    /// </summary>
    public void Cancel()
    {
        if (IsCancelled)
        {
            return;
        }

        foreach (var item in _items.Where(i => !i.IsCancelled))
        {
            item.Cancel();
        }

        IsCancelled = true;
        Touch();
        RecalculateTotal();
    }

    /// <summary>
    /// Performs validation of the sale entity using the SaleValidator rules.
    /// </summary>
    /// <returns>
    /// A <see cref="ValidationResultDetail"/> containing the validation outcome and errors.
    /// </returns>
    public ValidationResultDetail Validate()
    {
        var validator = new SaleValidator();
        var result = validator.Validate(this);
        return new ValidationResultDetail
        {
            IsValid = result.IsValid,
            Errors = result.Errors.Select(o => (ValidationErrorDetail)o)
        };
    }


    /// <summary>
    /// Retrieves an item from the list by the unique identifier
    /// </summary>
    /// <param name="itemId">The unique identifier of the item</param>
    /// <returns>Returns the sale item</returns>
    /// <exception cref="DomainException">Throws exception if the item was not found</exception>
    private SaleItem GetItem(Guid itemId)
    {
        var item = _items.FirstOrDefault(i => i.Id == itemId);
        if (item is null)
        {
            throw new DomainException("Sale item was not found.");
        }

        return item;
    }

    /// <summary>
    /// Calculate the total of the sale based on the not canceled items on the list
    /// </summary>
    private void RecalculateTotal()
    {
        TotalAmount = _items
            .Where(item => !item.IsCancelled)
            .Sum(item => item.TotalAmount);
    }

    /// <summary>
    /// Check if the sale is not canceled
    /// </summary>
    /// <exception cref="DomainException">Throw exception if it was canceled</exception>
    private void EnsureSaleIsActive()
    {
        if (IsCancelled)
        {
            throw new DomainException("Cancelled sales cannot be changed.");
        }
    }

    /// <summary>
    /// Update the date that the sale has been modified
    /// </summary>
    private void Touch()
    {
        UpdatedAt = DateTime.UtcNow;
    }

    /// <summary>
    /// Validate if the identifier was provided
    /// </summary>
    /// <param name="id">Unique identifier</param>
    /// <param name="fieldName">The name of the field</param>
    /// <returns>Return the same unique identifier</returns>
    /// <exception cref="DomainException">Throws exception if it was not provided</exception>
    private static Guid ValidateExternalId(Guid id, string fieldName)
    {
        if (id == Guid.Empty)
        {
            throw new DomainException($"{fieldName} id is required.");
        }

        return id;
    }

    /// <summary>
    /// Validate if a field information was not provided
    /// </summary>
    /// <param name="value">The value of the field</param>
    /// <param name="fieldName">The field name</param>
    /// <returns>Returns the value with no spaces(Trim)</returns>
    /// <exception cref="DomainException">Throws exception if tha value was not provided</exception>
    private static string ValidateRequiredText(string value, string fieldName)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            throw new DomainException($"{fieldName} is required.");
        }

        return value.Trim();
    }
}
