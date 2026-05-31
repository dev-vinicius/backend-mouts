namespace Ambev.DeveloperEvaluation.Domain.Repositories;

/// <summary>
/// Coordinates persistence changes for repositories that share the same context.
/// </summary>
public interface IUnitOfWork
{
    /// <summary>
    /// Commits pending changes only when there are tracked modifications.
    /// </summary>
    Task<int> CommitAsync(CancellationToken cancellationToken = default);
}
