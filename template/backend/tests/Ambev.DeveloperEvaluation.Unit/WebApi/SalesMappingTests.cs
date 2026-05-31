using Ambev.DeveloperEvaluation.Application.Sales.CancelSale;
using Ambev.DeveloperEvaluation.Application.Sales.CancelSaleItem;
using Ambev.DeveloperEvaluation.Application.Sales.Common;
using Ambev.DeveloperEvaluation.Application.Sales.CreateSale;
using Ambev.DeveloperEvaluation.Application.Sales.DeleteSale;
using Ambev.DeveloperEvaluation.Application.Sales.GetSale;
using Ambev.DeveloperEvaluation.Application.Sales.GetSales;
using Ambev.DeveloperEvaluation.Application.Sales.UpdateSale;
using Ambev.DeveloperEvaluation.WebApi.Features.Sales.CancelSaleItem;
using Ambev.DeveloperEvaluation.WebApi.Features.Sales.Common;
using Ambev.DeveloperEvaluation.WebApi.Features.Sales.CreateSale;
using Ambev.DeveloperEvaluation.WebApi.Features.Sales.GetSales;
using Ambev.DeveloperEvaluation.WebApi.Features.Sales.UpdateSale;
using AutoMapper;
using FluentAssertions;
using Xunit;
using WebApiCancelSaleItemProfile = Ambev.DeveloperEvaluation.WebApi.Features.Sales.CancelSaleItem.CancelSaleItemProfile;
using WebApiCancelSaleProfile = Ambev.DeveloperEvaluation.WebApi.Features.Sales.CancelSale.CancelSaleProfile;
using WebApiCreateSaleProfile = Ambev.DeveloperEvaluation.WebApi.Features.Sales.CreateSale.CreateSaleProfile;
using WebApiDeleteSaleProfile = Ambev.DeveloperEvaluation.WebApi.Features.Sales.DeleteSale.DeleteSaleProfile;
using WebApiGetSaleProfile = Ambev.DeveloperEvaluation.WebApi.Features.Sales.GetSale.GetSaleProfile;
using WebApiGetSalesProfile = Ambev.DeveloperEvaluation.WebApi.Features.Sales.GetSales.GetSalesProfile;
using WebApiSaleItemProfile = Ambev.DeveloperEvaluation.WebApi.Features.Sales.Common.SaleItemProfile;
using WebApiUpdateSaleProfile = Ambev.DeveloperEvaluation.WebApi.Features.Sales.UpdateSale.UpdateSaleProfile;

namespace Ambev.DeveloperEvaluation.Unit.WebApi;

public class SalesMappingTests
{
    private readonly IMapper _mapper;

    public SalesMappingTests()
    {
        var configuration = new MapperConfiguration(cfg =>
        {
            cfg.AddProfile<WebApiCancelSaleProfile>();
            cfg.AddProfile<WebApiCancelSaleItemProfile>();
            cfg.AddProfile<WebApiCreateSaleProfile>();
            cfg.AddProfile<WebApiDeleteSaleProfile>();
            cfg.AddProfile<WebApiGetSaleProfile>();
            cfg.AddProfile<WebApiGetSalesProfile>();
            cfg.AddProfile<WebApiSaleItemProfile>();
            cfg.AddProfile<WebApiUpdateSaleProfile>();
        });

        configuration.AssertConfigurationIsValid();
        _mapper = configuration.CreateMapper();
    }

    [Fact(DisplayName = "Given create sale request when mapping then creates command with items")]
    public void Map_CreateSaleRequest_ToCommand()
    {
        var request = CreateSaleRequest();

        var command = _mapper.Map<CreateSaleCommand>(request);

        command.Should().BeEquivalentTo(request, options => options
            .Excluding(ctx => ctx.Path.EndsWith(".Id", StringComparison.Ordinal)));
        command.Items.Should().AllBeOfType<CreateSaleItemCommand>();
    }

    [Fact(DisplayName = "Given create sale result when mapping then creates response with items")]
    public void Map_CreateSaleResult_ToResponse()
    {
        var result = CreateSaleResult();

        var response = _mapper.Map<CreateSaleResponse>(result);

        response.Should().BeEquivalentTo(result);
        response.Items.Should().AllBeOfType<SaleItemResponse>();
    }

    [Fact(DisplayName = "Given get sales request when mapping then creates command")]
    public void Map_GetSalesRequest_ToCommand()
    {
        var request = new GetSalesRequest
        {
            PageNumber = 2,
            PageSize = 5,
            SaleNumber = "SALE",
            CustomerName = "Customer",
            BranchName = "Branch",
            IsCancelled = false,
            SortBy = "total",
            SortDirection = "asc"
        };

        var command = _mapper.Map<GetSalesCommand>(request);

        command.Should().BeEquivalentTo(request);
    }

    [Fact(DisplayName = "Given get sales result when mapping then creates response")]
    public void Map_GetSalesResult_ToResponse()
    {
        var result = CreateGetSalesResult();

        var response = _mapper.Map<Ambev.DeveloperEvaluation.WebApi.Features.Sales.GetSales.GetSalesResponse>(result);

        response.Should().BeEquivalentTo(result);
    }

    [Fact(DisplayName = "Given sale id when mapping then creates get sale command")]
    public void Map_Guid_ToGetSaleCommand()
    {
        var id = Guid.NewGuid();

        var command = _mapper.Map<GetSaleCommand>(id);

        command.Id.Should().Be(id);
    }

    [Fact(DisplayName = "Given get sale result when mapping then creates response")]
    public void Map_GetSaleResult_ToResponse()
    {
        var result = CreateGetSaleResult();

        var response = _mapper.Map<Ambev.DeveloperEvaluation.WebApi.Features.Sales.GetSale.GetSaleResponse>(result);

        response.Should().BeEquivalentTo(result);
    }

    [Fact(DisplayName = "Given update sale request when mapping then creates command with items")]
    public void Map_UpdateSaleRequest_ToCommand()
    {
        var request = UpdateSaleRequest();

        var command = _mapper.Map<UpdateSaleCommand>(request);

        command.Should().BeEquivalentTo(request);
        command.Items.Should().AllBeOfType<UpdateSaleItemCommand>();
    }

    [Fact(DisplayName = "Given update sale result when mapping then creates response")]
    public void Map_UpdateSaleResult_ToResponse()
    {
        var result = CreateUpdateSaleResult();

        var response = _mapper.Map<UpdateSaleResponse>(result);

        response.Should().BeEquivalentTo(result);
    }

    [Fact(DisplayName = "Given sale id when mapping then creates delete sale command")]
    public void Map_Guid_ToDeleteSaleCommand()
    {
        var id = Guid.NewGuid();

        var command = _mapper.Map<DeleteSaleCommand>(id);

        command.Id.Should().Be(id);
    }

    [Fact(DisplayName = "Given sale id when mapping then creates cancel sale command")]
    public void Map_Guid_ToCancelSaleCommand()
    {
        var id = Guid.NewGuid();

        var command = _mapper.Map<CancelSaleCommand>(id);

        command.Id.Should().Be(id);
    }

    [Fact(DisplayName = "Given cancel sale item request when mapping then creates command")]
    public void Map_CancelSaleItemRequest_ToCommand()
    {
        var request = new CancelSaleItemRequest
        {
            SaleId = Guid.NewGuid(),
            ItemId = Guid.NewGuid()
        };

        var command = _mapper.Map<CancelSaleItemCommand>(request);

        command.Should().BeEquivalentTo(request);
    }

    private static CreateSaleRequest CreateSaleRequest()
    {
        return new CreateSaleRequest
        {
            SaleNumber = "SALE-001",
            SaleDate = DateTime.UtcNow,
            CustomerId = Guid.NewGuid(),
            CustomerName = "Customer",
            BranchId = Guid.NewGuid(),
            BranchName = "Branch",
            Items =
            [
                CreateSaleItemRequest()
            ]
        };
    }

    private static UpdateSaleRequest UpdateSaleRequest()
    {
        return new UpdateSaleRequest
        {
            SaleNumber = "SALE-001",
            SaleDate = DateTime.UtcNow,
            CustomerId = Guid.NewGuid(),
            CustomerName = "Customer",
            BranchId = Guid.NewGuid(),
            BranchName = "Branch",
            Items =
            [
                CreateSaleItemRequest(Guid.NewGuid())
            ]
        };
    }

    private static SaleItemRequest CreateSaleItemRequest(Guid? id = null)
    {
        return new SaleItemRequest
        {
            Id = id,
            ProductId = Guid.NewGuid(),
            ProductName = "Product",
            Quantity = 4,
            UnitPrice = 10
        };
    }

    private static CreateSaleResult CreateSaleResult()
    {
        return new CreateSaleResult
        {
            Id = Guid.NewGuid(),
            SaleNumber = "SALE-001",
            SaleDate = DateTime.UtcNow,
            CustomerId = Guid.NewGuid(),
            CustomerName = "Customer",
            BranchId = Guid.NewGuid(),
            BranchName = "Branch",
            TotalAmount = 36,
            IsCancelled = false,
            Items = [CreateSaleItemResult()]
        };
    }

    private static GetSaleResult CreateGetSaleResult()
    {
        var sale = CreateSaleResult();
        return new GetSaleResult
        {
            Id = sale.Id,
            SaleNumber = sale.SaleNumber,
            SaleDate = sale.SaleDate,
            CustomerId = sale.CustomerId,
            CustomerName = sale.CustomerName,
            BranchId = sale.BranchId,
            BranchName = sale.BranchName,
            TotalAmount = sale.TotalAmount,
            IsCancelled = sale.IsCancelled,
            Items = sale.Items
        };
    }

    private static GetSalesResult CreateGetSalesResult()
    {
        var sale = CreateSaleResult();
        return new GetSalesResult
        {
            Id = sale.Id,
            SaleNumber = sale.SaleNumber,
            SaleDate = sale.SaleDate,
            CustomerId = sale.CustomerId,
            CustomerName = sale.CustomerName,
            BranchId = sale.BranchId,
            BranchName = sale.BranchName,
            TotalAmount = sale.TotalAmount,
            IsCancelled = sale.IsCancelled,
            Items = sale.Items
        };
    }

    private static UpdateSaleResult CreateUpdateSaleResult()
    {
        var sale = CreateSaleResult();
        return new UpdateSaleResult
        {
            Id = sale.Id,
            SaleNumber = sale.SaleNumber,
            SaleDate = sale.SaleDate,
            CustomerId = sale.CustomerId,
            CustomerName = sale.CustomerName,
            BranchId = sale.BranchId,
            BranchName = sale.BranchName,
            TotalAmount = sale.TotalAmount,
            IsCancelled = sale.IsCancelled,
            Items = sale.Items
        };
    }

    private static SaleItemResult CreateSaleItemResult()
    {
        return new SaleItemResult
        {
            Id = Guid.NewGuid(),
            ProductId = Guid.NewGuid(),
            ProductName = "Product",
            Quantity = 4,
            UnitPrice = 10,
            DiscountPercentage = 0.10m,
            DiscountAmount = 4,
            TotalAmount = 36,
            IsCancelled = false
        };
    }
}
