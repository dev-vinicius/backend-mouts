using Ambev.DeveloperEvaluation.Domain.Entities;
using Ambev.DeveloperEvaluation.Domain.Repositories;
using System.Collections.Concurrent;

namespace Ambev.DeveloperEvaluation.Functional.Support.Fakes;

public class InMemorySaleRepository : ISaleRepository
{
    private readonly ConcurrentDictionary<Guid, Sale> _sales = new();

    public Task<Sale> CreateAsync(Sale sale, CancellationToken cancellationToken = default)
    {
        _sales[sale.Id] = sale;
        return Task.FromResult(sale);
    }

    public Task<Sale?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        _sales.TryGetValue(id, out var sale);
        return Task.FromResult(sale);
    }

    public Task<Sale?> GetBySaleNumberAsync(string saleNumber, CancellationToken cancellationToken = default)
    {
        var sale = _sales.Values.FirstOrDefault(x =>
            x.SaleNumber.Equals(saleNumber, StringComparison.OrdinalIgnoreCase));

        return Task.FromResult(sale);
    }

    public Task<IEnumerable<Sale>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        return Task.FromResult(_sales.Values.OrderByDescending(x => x.SaleDate).AsEnumerable());
    }

    public Task<(IEnumerable<Sale> Sales, int TotalCount)> SearchAsync(
        int pageNumber,
        int pageSize,
        string? saleNumber,
        string? customerName,
        string? branchName,
        bool? isCancelled,
        string? sortBy,
        bool descending,
        CancellationToken cancellationToken = default)
    {
        var query = _sales.Values.AsEnumerable();

        if (!string.IsNullOrWhiteSpace(saleNumber))
        {
            query = query.Where(x => x.SaleNumber.Contains(saleNumber, StringComparison.OrdinalIgnoreCase));
        }

        if (!string.IsNullOrWhiteSpace(customerName))
        {
            query = query.Where(x => x.CustomerName.Contains(customerName, StringComparison.OrdinalIgnoreCase));
        }

        if (!string.IsNullOrWhiteSpace(branchName))
        {
            query = query.Where(x => x.BranchName.Contains(branchName, StringComparison.OrdinalIgnoreCase));
        }

        if (isCancelled.HasValue)
        {
            query = query.Where(x => x.IsCancelled == isCancelled.Value);
        }

        query = (sortBy ?? "date").Trim().ToLowerInvariant() switch
        {
            "number" => descending ? query.OrderByDescending(x => x.SaleNumber) : query.OrderBy(x => x.SaleNumber),
            "customer" => descending ? query.OrderByDescending(x => x.CustomerName) : query.OrderBy(x => x.CustomerName),
            "branch" => descending ? query.OrderByDescending(x => x.BranchName) : query.OrderBy(x => x.BranchName),
            "total" => descending ? query.OrderByDescending(x => x.TotalAmount) : query.OrderBy(x => x.TotalAmount),
            _ => descending ? query.OrderByDescending(x => x.SaleDate) : query.OrderBy(x => x.SaleDate)
        };

        var sales = query.ToList();
        return Task.FromResult((
            sales.Skip((pageNumber - 1) * pageSize).Take(pageSize).AsEnumerable(),
            sales.Count));
    }

    public Task<Sale> UpdateAsync(Sale sale, CancellationToken cancellationToken = default)
    {
        _sales[sale.Id] = sale;
        return Task.FromResult(sale);
    }

    public Task<bool> DeleteAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return Task.FromResult(_sales.TryRemove(id, out _));
    }
}
