using Ambev.DeveloperEvaluation.Application.Common.Caching;
using Ambev.DeveloperEvaluation.Application.Sales.Common;
using Ambev.DeveloperEvaluation.Domain.Events;
using Ambev.DeveloperEvaluation.Domain.Repositories;
using FluentValidation;
using MediatR;

namespace Ambev.DeveloperEvaluation.Application.Sales.CancelSaleItem;

public class CancelSaleItemHandler : IRequestHandler<CancelSaleItemCommand, CancelSaleItemResponse>
{
    private readonly ISaleRepository _saleRepository;
    private readonly IMediator _mediator;
    private readonly ICacheService _cacheService;
    private readonly IUnitOfWork _unitOfWork;

    public CancelSaleItemHandler(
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

    public async Task<CancelSaleItemResponse> Handle(CancelSaleItemCommand request, CancellationToken cancellationToken)
    {
        var validator = new CancelSaleItemValidator();
        var validationResult = await validator.ValidateAsync(request, cancellationToken);

        if (!validationResult.IsValid)
            throw new ValidationException(validationResult.Errors);

        var sale = await _saleRepository.GetByIdAsync(request.SaleId, cancellationToken);
        if (sale is null)
            throw new KeyNotFoundException($"Sale with ID {request.SaleId} not found");

        sale.CancelItem(request.ItemId);
        await _saleRepository.UpdateAsync(sale, cancellationToken);
        await _unitOfWork.CommitAsync(cancellationToken);
        await _cacheService.RemoveAsync(SalesCacheKeys.ById(sale.Id), cancellationToken);
        await _cacheService.IncrementAsync(SalesCacheKeys.VersionKey, cancellationToken);
        var cancelledItem = sale.Items.First(item => item.Id == request.ItemId);
        await _mediator.Publish(new ItemCancelledEvent(sale.Id, cancelledItem), cancellationToken);

        return new CancelSaleItemResponse { Success = true };
    }
}
