using FluentValidation;

namespace Ambev.DeveloperEvaluation.WebApi.Features.Sales.GetSales;

public class GetSalesRequestValidator : AbstractValidator<GetSalesRequest>
{
    private static readonly string[] AllowedSorts = ["date", "number", "customer", "branch", "total"];
    private static readonly string[] AllowedDirections = ["asc", "desc"];

    public GetSalesRequestValidator()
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
