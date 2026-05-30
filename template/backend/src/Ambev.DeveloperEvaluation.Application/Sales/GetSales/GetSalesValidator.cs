using FluentValidation;

namespace Ambev.DeveloperEvaluation.Application.Sales.GetSales;

public class GetSalesValidator : AbstractValidator<GetSalesCommand>
{
    private static readonly string[] AllowedSorts = ["date", "number", "customer", "branch", "total"];
    private static readonly string[] AllowedDirections = ["asc", "desc"];

    public GetSalesValidator()
    {
        RuleFor(x => x.PageNumber).GreaterThan(0);
        RuleFor(x => x.PageSize).InclusiveBetween(1, 100);
        RuleFor(x => x.SortBy)
            .Must(value => string.IsNullOrWhiteSpace(value) || AllowedSorts.Contains(value.Trim().ToLowerInvariant()))
            .WithMessage("SortBy must be one of: date, number, customer, branch, total.");
        RuleFor(x => x.SortDirection)
            .Must(value => string.IsNullOrWhiteSpace(value) || AllowedDirections.Contains(value.Trim().ToLowerInvariant()))
            .WithMessage("SortDirection must be asc or desc.");
    }
}
