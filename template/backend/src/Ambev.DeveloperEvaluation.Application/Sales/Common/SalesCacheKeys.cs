using Ambev.DeveloperEvaluation.Application.Sales.GetSales;
using System.Security.Cryptography;
using System.Text;

namespace Ambev.DeveloperEvaluation.Application.Sales.Common;

public static class SalesCacheKeys
{
    public const string VersionKey = "sales:version";

    public static string ById(Guid saleId)
    {
        return $"sales:id:{saleId}";
    }

    public static string Search(GetSalesCommand command, long version)
    {
        var rawKey = string.Join(
            '|',
            version,
            command.PageNumber,
            command.PageSize,
            command.SaleNumber?.Trim().ToLowerInvariant(),
            command.CustomerName?.Trim().ToLowerInvariant(),
            command.BranchName?.Trim().ToLowerInvariant(),
            command.IsCancelled?.ToString(),
            command.SortBy?.Trim().ToLowerInvariant(),
            command.SortDirection?.Trim().ToLowerInvariant());

        var hash = Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(rawKey)));
        return $"sales:search:{hash}";
    }
}
