using Ambev.DeveloperEvaluation.Application.Common.Caching;
using Ambev.DeveloperEvaluation.Application.Sales.Common;
using Ambev.DeveloperEvaluation.Domain.Events;
using Ambev.DeveloperEvaluation.Domain.Repositories;
using FluentValidation;
using MediatR;

namespace Ambev.DeveloperEvaluation.Application.Sales.CancelSale;

public class CancelSaleHandler : IRequestHandler<CancelSaleCommand, CancelSaleResponse>
{
    private readonly ISaleRepository _saleRepository;
    private readonly IMediator _mediator;
    private readonly ICacheService _cacheService;
    private readonly IUnitOfWork _unitOfWork;

    public CancelSaleHandler(
        ISaleRepository saleRepository,
        IMediator mediator,
        ICacheService cacheService,
        IUnitOfWork unitOfWork)
    {
        _saleRepository = saleRepository;
        _mediator = mediator;
        _cacheService = cacheService;
        _unitOfWork = unitOfWork;
    }

    public async Task<CancelSaleResponse> Handle(CancelSaleCommand request, CancellationToken cancellationToken)
    {
        var validator = new CancelSaleValidator();
        var validationResult = await validator.ValidateAsync(request, cancellationToken);

        if (!validationResult.IsValid)
            throw new ValidationException(validationResult.Errors);

        var sale = await _saleRepository.GetByIdAsync(request.Id, cancellationToken);
        if (sale is null)
            throw new KeyNotFoundException($"Sale with ID {request.Id} not found");

        sale.Cancel();
        var updatedSale = await _saleRepository.UpdateAsync(sale, cancellationToken);
        await _unitOfWork.CommitAsync(cancellationToken);
        await _cacheService.RemoveAsync(SalesCacheKeys.ById(updatedSale.Id), cancellationToken);
        await _cacheService.IncrementAsync(SalesCacheKeys.VersionKey, cancellationToken);
        await _mediator.Publish(new SaleCancelledEvent(updatedSale), cancellationToken);

        return new CancelSaleResponse { Success = true };
    }
}
