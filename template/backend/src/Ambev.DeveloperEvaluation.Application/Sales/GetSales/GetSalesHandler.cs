using Ambev.DeveloperEvaluation.Application.Common.Caching;
using Ambev.DeveloperEvaluation.Application.Sales.Common;
using Ambev.DeveloperEvaluation.Domain.Repositories;
using AutoMapper;
using FluentValidation;
using MediatR;

namespace Ambev.DeveloperEvaluation.Application.Sales.GetSales;

public class GetSalesHandler : IRequestHandler<GetSalesCommand, Common.PagedResult<GetSalesResult>>
{
    private static readonly TimeSpan CacheExpiration = TimeSpan.FromMinutes(5);
    private readonly ISaleRepository _saleRepository;
    private readonly IMapper _mapper;
    private readonly ICacheService _cacheService;

    public GetSalesHandler(ISaleRepository saleRepository, IMapper mapper, ICacheService cacheService)
    {
        _saleRepository = saleRepository;
        _mapper = mapper;
        _cacheService = cacheService;
    }

    public async Task<Common.PagedResult<GetSalesResult>> Handle(GetSalesCommand request, CancellationToken cancellationToken)
    {
        var validator = new GetSalesValidator();
        var validationResult = await validator.ValidateAsync(request, cancellationToken);

        if (!validationResult.IsValid)
            throw new ValidationException(validationResult.Errors);

        var version = await _cacheService.GetAsync<long>(SalesCacheKeys.VersionKey, cancellationToken);
        var cacheKey = SalesCacheKeys.Search(request, version);
        var cachedResult = await _cacheService.GetAsync<Common.PagedResult<GetSalesResult>>(cacheKey, cancellationToken);
        if (cachedResult is not null)
            return cachedResult;

        var descending = !string.Equals(request.SortDirection, "asc", StringComparison.OrdinalIgnoreCase);
        var (sales, totalCount) = await _saleRepository.SearchAsync(
            request.PageNumber,
            request.PageSize,
            request.SaleNumber,
            request.CustomerName,
            request.BranchName,
            request.IsCancelled,
            request.SortBy,
            descending,
            cancellationToken);

        var result = new Common.PagedResult<GetSalesResult>
        {
            Items = _mapper.Map<List<GetSalesResult>>(sales),
            CurrentPage = request.PageNumber,
            PageSize = request.PageSize,
            TotalCount = totalCount,
            TotalPages = (int)Math.Ceiling(totalCount / (double)request.PageSize)
        };

        await _cacheService.SetAsync(cacheKey, result, CacheExpiration, cancellationToken);

        return result;
    }
}
