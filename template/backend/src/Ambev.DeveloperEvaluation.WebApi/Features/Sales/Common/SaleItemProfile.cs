using Ambev.DeveloperEvaluation.Application.Sales.Common;
using AutoMapper;

namespace Ambev.DeveloperEvaluation.WebApi.Features.Sales.Common;

public class SaleItemProfile : Profile
{
    public SaleItemProfile()
    {
        CreateMap<SaleItemResult, SaleItemResponse>();
    }
}
