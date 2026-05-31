using Ambev.DeveloperEvaluation.Application.Sales.GetSale;
using AutoMapper;

namespace Ambev.DeveloperEvaluation.WebApi.Features.Sales.GetSale;

public class GetSaleProfile : Profile
{
    public GetSaleProfile()
    {
        CreateMap<Guid, GetSaleCommand>().ForMember(x => x.Id, opt => opt.MapFrom(src => src));
        CreateMap<GetSaleResult, GetSaleResponse>();
    }
}
