using Ambev.DeveloperEvaluation.Application.Common.Caching;
using Ambev.DeveloperEvaluation.Application.Sales.CancelSaleItem;
using Ambev.DeveloperEvaluation.Domain.Events;
using Ambev.DeveloperEvaluation.Domain.Repositories;
using FluentAssertions;
using MediatR;
using NSubstitute;
using Xunit;

namespace Ambev.DeveloperEvaluation.Unit.Application;

public class CancelSaleItemHandlerTests
{
    private readonly ISaleRepository _saleRepository;
    private readonly IMediator _mediator;
    private readonly ICacheService _cacheService;
    private readonly IUnitOfWork _unitOfWork;
    private readonly CancelSaleItemHandler _handler;

    public CancelSaleItemHandlerTests()
    {
        _saleRepository = Substitute.For<ISaleRepository>();
        _mediator = Substitute.For<IMediator>();
        _cacheService = Substitute.For<ICacheService>();
        _unitOfWork = Substitute.For<IUnitOfWork>();
        _handler = new CancelSaleItemHandler(_saleRepository, _mediator, _cacheService, _unitOfWork);
    }

    [Fact(DisplayName = "Given active sale item when cancelling then publishes item cancelled event")]
    public async Task Handle_ValidRequest_CancelsItemAndPublishesEvent()
    {
        var sale = CreateSaleHandlerTestData.GenerateSale();
        var item = sale.Items.First();
        var command = new CancelSaleItemCommand { SaleId = sale.Id, ItemId = item.Id };

        _saleRepository.GetByIdAsync(sale.Id, Arg.Any<CancellationToken>()).Returns(sale);
        _saleRepository.UpdateAsync(sale, Arg.Any<CancellationToken>()).Returns(sale);

        var result = await _handler.Handle(command, CancellationToken.None);

        result.Success.Should().BeTrue();
        item.IsCancelled.Should().BeTrue();
        await _saleRepository.Received(1).UpdateAsync(sale, Arg.Any<CancellationToken>());
        await _unitOfWork.Received(1).CommitAsync(Arg.Any<CancellationToken>());
        await _cacheService.Received(1).RemoveAsync(Arg.Any<string>(), Arg.Any<CancellationToken>());
        await _cacheService.Received(1).IncrementAsync(Arg.Any<string>(), Arg.Any<CancellationToken>());
        await _mediator.Received(1).Publish(Arg.Any<ItemCancelledEvent>(), Arg.Any<CancellationToken>());
    }
}
