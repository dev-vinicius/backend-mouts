using Ambev.DeveloperEvaluation.Application.Common.Caching;
using Ambev.DeveloperEvaluation.Application.Sales.Common;
using Ambev.DeveloperEvaluation.Application.Sales.GetSales;
using Ambev.DeveloperEvaluation.Domain.Repositories;
using AutoMapper;
using FluentAssertions;
using NSubstitute;
using Xunit;

namespace Ambev.DeveloperEvaluation.Unit.Application;

public class GetSalesHandlerTests
{
    private readonly ISaleRepository _saleRepository;
    private readonly IMapper _mapper;
    private readonly ICacheService _cacheService;
    private readonly GetSalesHandler _handler;

    public GetSalesHandlerTests()
    {
        _saleRepository = Substitute.For<ISaleRepository>();
        _mapper = Substitute.For<IMapper>();
        _cacheService = Substitute.For<ICacheService>();
        _handler = new GetSalesHandler(_saleRepository, _mapper, _cacheService);
    }

    [Fact(DisplayName = "Given paged search request when handling then returns paged sales")]
    public async Task Handle_ValidRequest_ReturnsPagedResult()
    {
        var sales = new[] { CreateSaleHandlerTestData.GenerateSale(), CreateSaleHandlerTestData.GenerateSale() };
        var mapped = new List<GetSalesResult>
        {
            new() { Id = sales[0].Id, SaleNumber = sales[0].SaleNumber },
            new() { Id = sales[1].Id, SaleNumber = sales[1].SaleNumber }
        };

        _saleRepository.SearchAsync(1, 10, null, null, null, null, "date", true, Arg.Any<CancellationToken>())
            .Returns((sales, 2));
        _mapper.Map<List<GetSalesResult>>(sales).Returns(mapped);

        var result = await _handler.Handle(new GetSalesCommand(), CancellationToken.None);

        result.TotalCount.Should().Be(2);
        result.CurrentPage.Should().Be(1);
        result.Items.Should().HaveCount(2);
        await _cacheService.Received(1).SetAsync(Arg.Any<string>(), Arg.Any<PagedResult<GetSalesResult>>(), Arg.Any<TimeSpan>(), Arg.Any<CancellationToken>());
    }
}
