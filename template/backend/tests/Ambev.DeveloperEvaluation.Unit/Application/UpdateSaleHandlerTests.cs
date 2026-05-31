using Ambev.DeveloperEvaluation.Application.Common.Caching;
using Ambev.DeveloperEvaluation.Application.Sales.UpdateSale;
using Ambev.DeveloperEvaluation.Domain.Events;
using Ambev.DeveloperEvaluation.Domain.Repositories;
using AutoMapper;
using FluentAssertions;
using MediatR;
using NSubstitute;
using Xunit;

namespace Ambev.DeveloperEvaluation.Unit.Application;

public class UpdateSaleHandlerTests
{
    private readonly ISaleRepository _saleRepository;
    private readonly IMapper _mapper;
    private readonly IMediator _mediator;
    private readonly ICacheService _cacheService;
    private readonly IUnitOfWork _unitOfWork;
    private readonly UpdateSaleHandler _handler;

    public UpdateSaleHandlerTests()
    {
        _saleRepository = Substitute.For<ISaleRepository>();
        _mapper = Substitute.For<IMapper>();
        _mediator = Substitute.For<IMediator>();
        _cacheService = Substitute.For<ICacheService>();
        _unitOfWork = Substitute.For<IUnitOfWork>();
        _handler = new UpdateSaleHandler(_saleRepository, _mapper, _mediator, _cacheService, _unitOfWork);
    }

    [Fact(DisplayName = "Given existing sale when updating then replaces data and returns result")]
    public async Task Handle_ValidRequest_ReturnsUpdatedSale()
    {
        var sale = CreateSaleHandlerTestData.GenerateSale();
        var originalItemIds = sale.Items.Select(item => item.Id).ToList();
        var command = CreateSaleHandlerTestData.GenerateUpdateCommandFromSale(sale);
        var expectedResult = new UpdateSaleResult
        {
            Id = sale.Id,
            SaleNumber = command.SaleNumber
        };

        _saleRepository.GetByIdAsync(sale.Id, Arg.Any<CancellationToken>()).Returns(sale);
        _saleRepository.GetBySaleNumberAsync(command.SaleNumber, Arg.Any<CancellationToken>())
            .Returns((Ambev.DeveloperEvaluation.Domain.Entities.Sale?)null);
        _saleRepository.UpdateAsync(sale, Arg.Any<CancellationToken>()).Returns(sale);
        _mapper.Map<UpdateSaleResult>(sale).Returns(expectedResult);

        var result = await _handler.Handle(command, CancellationToken.None);

        result.Id.Should().Be(sale.Id);
        sale.Items.Select(item => item.Id).Should().BeEquivalentTo(originalItemIds);
        await _saleRepository.Received(1).UpdateAsync(sale, Arg.Any<CancellationToken>());
        await _unitOfWork.Received(1).CommitAsync(Arg.Any<CancellationToken>());
        await _cacheService.Received(1).RemoveAsync(Arg.Any<string>(), Arg.Any<CancellationToken>());
        await _cacheService.Received(1).IncrementAsync(Arg.Any<string>(), Arg.Any<CancellationToken>());
        await _mediator.Received(1).Publish(Arg.Any<SaleModifiedEvent>(), Arg.Any<CancellationToken>());
    }
}
