using Ambev.DeveloperEvaluation.Application.Common.Caching;
using Ambev.DeveloperEvaluation.Application.Sales.Common;
using Ambev.DeveloperEvaluation.Domain.Events;
using Ambev.DeveloperEvaluation.Domain.Repositories;
using AutoMapper;
using FluentValidation;
using MediatR;

namespace Ambev.DeveloperEvaluation.Application.Sales.UpdateSale;

public class UpdateSaleHandler : IRequestHandler<UpdateSaleCommand, UpdateSaleResult>
{
    private readonly ISaleRepository _saleRepository;
    private readonly IMapper _mapper;
    private readonly IMediator _mediator;
    private readonly ICacheService _cacheService;
    private readonly IUnitOfWork _unitOfWork;

    public UpdateSaleHandler(
        ISaleRepository saleRepository,
        IMapper mapper,
        IMediator mediator,
        ICacheService cacheService,
        IUnitOfWork unitOfWork)
    {
        _saleRepository = saleRepository;
        _mapper = mapper;
        _mediator = mediator;
        _cacheService = cacheService;
        _unitOfWork = unitOfWork;
    }

    public async Task<UpdateSaleResult> Handle(UpdateSaleCommand request, CancellationToken cancellationToken)
    {
        var validator = new UpdateSaleValidator();
        var validationResult = await validator.ValidateAsync(request, cancellationToken);

        if (!validationResult.IsValid)
            throw new ValidationException(validationResult.Errors);

        var sale = await _saleRepository.GetByIdAsync(request.Id, cancellationToken);
        if (sale is null)
            throw new KeyNotFoundException($"Sale with ID {request.Id} not found");

        var existingWithSameNumber = await _saleRepository.GetBySaleNumberAsync(request.SaleNumber, cancellationToken);
        if (existingWithSameNumber is not null && existingWithSameNumber.Id != request.Id)
            throw new InvalidOperationException($"Sale with number {request.SaleNumber} already exists");

        sale.UpdateDetails(
            request.SaleNumber,
            request.SaleDate,
            request.CustomerId,
            request.CustomerName,
            request.BranchId,
            request.BranchName);

        var requestedExistingIds = request.Items
            .Where(item => item.Id.HasValue && item.Id.Value != Guid.Empty)
            .Select(item => item.Id!.Value)
            .ToHashSet();

        foreach (var existingItem in sale.Items.Where(item => !requestedExistingIds.Contains(item.Id)).ToList())
        {
            sale.RemoveItem(existingItem.Id);
        }

        foreach (var item in request.Items)
        {
            if (item.Id.HasValue && item.Id.Value != Guid.Empty)
            {
                sale.UpdateItem(item.Id.Value, item.ProductId, item.ProductName, item.Quantity, item.UnitPrice);
                continue;
            }

            sale.AddItem(item.ProductId, item.ProductName, item.Quantity, item.UnitPrice);
        }

        var updatedSale = await _saleRepository.UpdateAsync(sale, cancellationToken);
        await _unitOfWork.CommitAsync(cancellationToken);
        await _cacheService.RemoveAsync(SalesCacheKeys.ById(updatedSale.Id), cancellationToken);
        await _cacheService.IncrementAsync(SalesCacheKeys.VersionKey, cancellationToken);
        await _mediator.Publish(new SaleModifiedEvent(updatedSale), cancellationToken);

        return _mapper.Map<UpdateSaleResult>(updatedSale);
    }
}
