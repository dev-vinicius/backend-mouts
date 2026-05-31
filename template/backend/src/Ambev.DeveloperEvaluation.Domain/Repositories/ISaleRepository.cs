using Ambev.DeveloperEvaluation.Domain.Entities;

namespace Ambev.DeveloperEvaluation.Domain.Repositories;

/// <summary>
/// Repository contract for Sale entity operations.
/// </summary>
public interface ISaleRepository
{
    /// <summary>
    /// Create a new sale in the repository
    /// </summary>
    /// <param name="sale">The sale that has been made</param>
    /// <param name="cancellationToken">Cencellation token</param>
    /// <returns>The created sale</returns>
    Task<Sale> CreateAsync(Sale sale, CancellationToken cancellationToken = default);

    /// <summary>
    /// Retrieves a sale by their unique identifier
    /// </summary>
    /// <param name="id">The unique identifier of the sale</param>
    /// <param name="cancellationToken">Canecellation token</param>
    /// <returns>The sale if found, null otherwise</returns>
    Task<Sale?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);

    /// <summary>
    /// Retrieves a sale by number
    /// </summary>
    /// <param name="saleNumber">The number of the sale</param>
    /// <param name="cancellationToken">Canecellation token</param>
    /// <returns>The sale if found, null otherwise</returns>
    Task<Sale?> GetBySaleNumberAsync(string saleNumber, CancellationToken cancellationToken = default);

    /// <summary>
    /// Retrieves all the sales
    /// </summary>
    /// <param name="cancellationToken">Cencellation token</param>
    /// <returns>All the sales in the repository</returns>
    Task<IEnumerable<Sale>> GetAllAsync(CancellationToken cancellationToken = default);

    /// <summary>
    /// Searches sales using filters, sorting and pagination.
    /// </summary>
    Task<(IEnumerable<Sale> Sales, int TotalCount)> SearchAsync(
        int pageNumber,
        int pageSize,
        string? saleNumber,
        string? customerName,
        string? branchName,
        bool? isCancelled,
        string? sortBy,
        bool descending,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Updates a sale in the repository
    /// </summary>
    /// <param name="sale">The sale to update</param>
    /// <param name="cancellationToken"></param>
    /// <returns>The updated sale</returns>
    Task<Sale> UpdateAsync(Sale sale, CancellationToken cancellationToken = default);

    /// <summary>
    /// Delte the sale from the repository
    /// </summary>
    /// <param name="id"></param>
    /// <param name="cancellationToken"></param>
    /// <returns>True if the user was deleted, false if not found</returns>
    Task<bool> DeleteAsync(Guid id, CancellationToken cancellationToken = default);
}
