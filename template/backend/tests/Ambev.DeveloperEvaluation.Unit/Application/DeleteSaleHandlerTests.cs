using Ambev.DeveloperEvaluation.Application.Common.Caching;
using Ambev.DeveloperEvaluation.Application.Sales.Common;
using Ambev.DeveloperEvaluation.Application.Sales.DeleteSale;
using Ambev.DeveloperEvaluation.Domain.Repositories;
using FluentAssertions;
using FluentValidation;
using NSubstitute;
using Xunit;

namespace Ambev.DeveloperEvaluation.Unit.Application;

public class DeleteSaleHandlerTests
{
    private readonly ISaleRepository _saleRepository;
    private readonly ICacheService _cacheService;
    private readonly IUnitOfWork _unitOfWork;
    private readonly DeleteSaleHandler _handler;

    public DeleteSaleHandlerTests()
    {
        _saleRepository = Substitute.For<ISaleRepository>();
        _cacheService = Substitute.For<ICacheService>();
        _unitOfWork = Substitute.For<IUnitOfWork>();
        _handler = new DeleteSaleHandler(_saleRepository, _cacheService, _unitOfWork);
    }

    [Fact(DisplayName = "Given existing sale when deleting then commits and invalidates cache")]
    public async Task Handle_ExistingSale_CommitsAndInvalidatesCache()
    {
        var id = Guid.NewGuid();
        _saleRepository.DeleteAsync(id, Arg.Any<CancellationToken>()).Returns(true);

        var result = await _handler.Handle(new DeleteSaleCommand { Id = id }, CancellationToken.None);

        result.Success.Should().BeTrue();
        await _unitOfWork.Received(1).CommitAsync(Arg.Any<CancellationToken>());
        await _cacheService.Received(1).RemoveAsync(SalesCacheKeys.ById(id), Arg.Any<CancellationToken>());
        await _cacheService.Received(1).IncrementAsync(SalesCacheKeys.VersionKey, Arg.Any<CancellationToken>());
    }

    [Fact(DisplayName = "Given missing sale when deleting then throws not found and does not commit")]
    public async Task Handle_MissingSale_ThrowsKeyNotFound()
    {
        var id = Guid.NewGuid();
        _saleRepository.DeleteAsync(id, Arg.Any<CancellationToken>()).Returns(false);

        var act = () => _handler.Handle(new DeleteSaleCommand { Id = id }, CancellationToken.None);

        await act.Should().ThrowAsync<KeyNotFoundException>()
            .WithMessage($"Sale with ID {id} not found");
        await _unitOfWork.DidNotReceive().CommitAsync(Arg.Any<CancellationToken>());
    }

    [Fact(DisplayName = "Given empty id when deleting sale then throws validation exception")]
    public async Task Handle_EmptyId_ThrowsValidationException()
    {
        var act = () => _handler.Handle(new DeleteSaleCommand { Id = Guid.Empty }, CancellationToken.None);

        await act.Should().ThrowAsync<ValidationException>();
    }
}
