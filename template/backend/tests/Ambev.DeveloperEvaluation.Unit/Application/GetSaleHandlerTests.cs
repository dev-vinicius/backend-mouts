using Ambev.DeveloperEvaluation.Application.Common.Caching;
using Ambev.DeveloperEvaluation.Application.Sales.Common;
using Ambev.DeveloperEvaluation.Application.Sales.GetSale;
using Ambev.DeveloperEvaluation.Domain.Repositories;
using AutoMapper;
using FluentAssertions;
using FluentValidation;
using NSubstitute;
using Xunit;

namespace Ambev.DeveloperEvaluation.Unit.Application;

public class GetSaleHandlerTests
{
    private readonly ISaleRepository _saleRepository;
    private readonly IMapper _mapper;
    private readonly ICacheService _cacheService;
    private readonly GetSaleHandler _handler;

    public GetSaleHandlerTests()
    {
        _saleRepository = Substitute.For<ISaleRepository>();
        _mapper = Substitute.For<IMapper>();
        _cacheService = Substitute.For<ICacheService>();
        _handler = new GetSaleHandler(_saleRepository, _mapper, _cacheService);
    }

    [Fact(DisplayName = "Given cached sale when getting by id then returns cache without repository call")]
    public async Task Handle_CachedSale_ReturnsCachedResult()
    {
        var id = Guid.NewGuid();
        var cached = new GetSaleResult { Id = id, SaleNumber = "S-001" };

        _cacheService.GetAsync<GetSaleResult>(SalesCacheKeys.ById(id), Arg.Any<CancellationToken>())
            .Returns(cached);

        var result = await _handler.Handle(new GetSaleCommand { Id = id }, CancellationToken.None);

        result.Should().BeSameAs(cached);
        await _saleRepository.DidNotReceive().GetByIdAsync(Arg.Any<Guid>(), Arg.Any<CancellationToken>());
    }

    [Fact(DisplayName = "Given existing sale and cache miss when getting by id then stores and returns result")]
    public async Task Handle_ExistingSale_CachesAndReturnsResult()
    {
        var sale = CreateSaleHandlerTestData.GenerateSale();
        var mapped = new GetSaleResult { Id = sale.Id, SaleNumber = sale.SaleNumber };

        _cacheService.GetAsync<GetSaleResult>(SalesCacheKeys.ById(sale.Id), Arg.Any<CancellationToken>())
            .Returns((GetSaleResult?)null);
        _saleRepository.GetByIdAsync(sale.Id, Arg.Any<CancellationToken>()).Returns(sale);
        _mapper.Map<GetSaleResult>(sale).Returns(mapped);

        var result = await _handler.Handle(new GetSaleCommand { Id = sale.Id }, CancellationToken.None);

        result.Should().BeEquivalentTo(mapped);
        await _cacheService.Received(1).SetAsync(SalesCacheKeys.ById(sale.Id), mapped, Arg.Any<TimeSpan>(), Arg.Any<CancellationToken>());
    }

    [Fact(DisplayName = "Given missing sale when getting by id then throws not found")]
    public async Task Handle_MissingSale_ThrowsKeyNotFound()
    {
        var id = Guid.NewGuid();
        _cacheService.GetAsync<GetSaleResult>(SalesCacheKeys.ById(id), Arg.Any<CancellationToken>())
            .Returns((GetSaleResult?)null);
        _saleRepository.GetByIdAsync(id, Arg.Any<CancellationToken>())
            .Returns((global::Ambev.DeveloperEvaluation.Domain.Entities.Sale?)null);

        var act = () => _handler.Handle(new GetSaleCommand { Id = id }, CancellationToken.None);

        await act.Should().ThrowAsync<KeyNotFoundException>()
            .WithMessage($"Sale with ID {id} not found");
    }

    [Fact(DisplayName = "Given empty id when getting sale then throws validation exception")]
    public async Task Handle_EmptyId_ThrowsValidationException()
    {
        var act = () => _handler.Handle(new GetSaleCommand { Id = Guid.Empty }, CancellationToken.None);

        await act.Should().ThrowAsync<ValidationException>();
    }
}
