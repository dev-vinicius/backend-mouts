using Ambev.DeveloperEvaluation.Application.Common.Caching;
using Ambev.DeveloperEvaluation.Application.Sales.Common;
using Ambev.DeveloperEvaluation.Domain.Repositories;
using FluentValidation;
using MediatR;

namespace Ambev.DeveloperEvaluation.Application.Sales.DeleteSale;

public class DeleteSaleHandler : IRequestHandler<DeleteSaleCommand, DeleteSaleResponse>
{
    private readonly ISaleRepository _saleRepository;
    private readonly ICacheService _cacheService;
    private readonly IUnitOfWork _unitOfWork;

    public DeleteSaleHandler(ISaleRepository saleRepository, ICacheService cacheService, IUnitOfWork unitOfWork)
    {
        _saleRepository = saleRepository;
        _cacheService = cacheService;
        _unitOfWork = unitOfWork;
    }

    public async Task<DeleteSaleResponse> Handle(DeleteSaleCommand request, CancellationToken cancellationToken)
    {
        var validator = new DeleteSaleValidator();
        var validationResult = await validator.ValidateAsync(request, cancellationToken);

        if (!validationResult.IsValid)
            throw new ValidationException(validationResult.Errors);

        var success = await _saleRepository.DeleteAsync(request.Id, cancellationToken);
        if (!success)
            throw new KeyNotFoundException($"Sale with ID {request.Id} not found");

        await _unitOfWork.CommitAsync(cancellationToken);
        await _cacheService.RemoveAsync(SalesCacheKeys.ById(request.Id), cancellationToken);
        await _cacheService.IncrementAsync(SalesCacheKeys.VersionKey, cancellationToken);

        return new DeleteSaleResponse { Success = true };
    }
}
