using Ambev.DeveloperEvaluation.Domain.Entities;
using FluentValidation;

namespace Ambev.DeveloperEvaluation.Domain.Validation;

public class SaleItemValidator : AbstractValidator<SaleItem>
{
    public SaleItemValidator()
    {
        RuleFor(item => item.SaleId)
            .NotEmpty()
            .WithMessage("Sale id is required.");

        RuleFor(item => item.ProductId)
            .NotEmpty()
            .WithMessage("Product id is required.");

        RuleFor(item => item.ProductName)
            .NotEmpty()
            .WithMessage("Product name is required.")
            .MaximumLength(200)
            .WithMessage("Product name cannot be longer than 200 characters.");

        RuleFor(item => item.Quantity)
            .GreaterThan(0)
            .WithMessage("Item quantity must be greater than zero.")
            .LessThanOrEqualTo(20)
            .WithMessage("It's not possible to sell above 20 identical items.");

        RuleFor(item => item.UnitPrice)
            .GreaterThan(0)
            .WithMessage("Item unit price must be greater than zero.");

        RuleFor(item => item.DiscountPercentage)
            .InclusiveBetween(0m, 0.20m)
            .WithMessage("Discount percentage must be between 0 and 20%.");

        RuleFor(item => item)
            .Must(HaveExpectedDiscountTier)
            .WithMessage("Discount percentage does not match the quantity-based discount rules.");

        RuleFor(item => item.TotalAmount)
            .GreaterThanOrEqualTo(0)
            .WithMessage("Item total amount cannot be negative.");
    }

    private static bool HaveExpectedDiscountTier(SaleItem item)
    {
        var expectedDiscount = item.Quantity switch
        {
            >= 10 and <= 20 => 0.20m,
            >= 4 => 0.10m,
            _ => 0m
        };

        return item.IsCancelled || item.DiscountPercentage == expectedDiscount;
    }
}
