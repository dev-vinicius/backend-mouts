using Ambev.DeveloperEvaluation.Domain.Repositories;

namespace Ambev.DeveloperEvaluation.Functional.Support.Fakes;

public class FunctionalUnitOfWork : IUnitOfWork
{
    public Task<int> CommitAsync(CancellationToken cancellationToken = default)
    {
        return Task.FromResult(1);
    }
}
