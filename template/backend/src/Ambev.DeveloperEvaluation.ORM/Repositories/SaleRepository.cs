using Ambev.DeveloperEvaluation.Domain.Entities;
using Ambev.DeveloperEvaluation.Domain.Repositories;
using Microsoft.EntityFrameworkCore;

namespace Ambev.DeveloperEvaluation.ORM.Repositories;

public class SaleRepository : ISaleRepository
{
    private readonly DefaultContext _context;

    public SaleRepository(DefaultContext context)
    {
        _context = context;
    }

    public async Task<Sale> CreateAsync(Sale sale, CancellationToken cancellationToken = default)
    {
        await _context.Sales.AddAsync(sale, cancellationToken);
        await _context.SaveChangesAsync(cancellationToken);
        return sale;
    }

    public async Task<Sale?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return await _context.Sales
            .Include(x => x.Items)
            .FirstOrDefaultAsync(x => x.Id == id, cancellationToken);
    }

    public async Task<Sale?> GetBySaleNumberAsync(string saleNumber, CancellationToken cancellationToken = default)
    {
        return await _context.Sales
            .Include(x => x.Items)
            .FirstOrDefaultAsync(x => x.SaleNumber == saleNumber, cancellationToken);
    }

    public async Task<IEnumerable<Sale>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        return await _context.Sales
            .Include(x => x.Items)
            .OrderByDescending(x => x.SaleDate)
            .ToListAsync(cancellationToken);
    }

    public async Task<(IEnumerable<Sale> Sales, int TotalCount)> SearchAsync(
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
        var query = _context.Sales
            .AsNoTracking()
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(saleNumber))
        {
            query = query.Where(x => x.SaleNumber.Contains(saleNumber));
        }

        if (!string.IsNullOrWhiteSpace(customerName))
        {
            query = query.Where(x => x.CustomerName.Contains(customerName));
        }

        if (!string.IsNullOrWhiteSpace(branchName))
        {
            query = query.Where(x => x.BranchName.Contains(branchName));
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

        var totalCount = await query.CountAsync(cancellationToken);
        var sales = await query
            .Include(x => x.Items)
            .Skip((pageNumber - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync(cancellationToken);

        return (sales, totalCount);
    }

    public async Task<Sale> UpdateAsync(Sale sale, CancellationToken cancellationToken = default)
    {
        _context.Sales.Update(sale);
        await _context.SaveChangesAsync(cancellationToken);
        return sale;
    }

    public async Task<bool> DeleteAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var sale = await GetByIdAsync(id, cancellationToken);
        if (sale is null)
            return false;

        _context.Sales.Remove(sale);
        await _context.SaveChangesAsync(cancellationToken);
        return true;
    }
}
