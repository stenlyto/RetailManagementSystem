using MediatR;
using RetailManagementSystem.Domain.Services;

namespace RetailManagementSystem.Application.UseCases.Central.Products.Commands;

public class ReceiveDeleteFromStoreCommandHandler : IRequestHandler<ReceiveDeleteFromStoreCommand, bool>
{
	private readonly ICentralProductService _productService;

	public ReceiveDeleteFromStoreCommandHandler(ICentralProductService productService)
	{
		_productService = productService;
	}

	public async Task<bool> Handle(ReceiveDeleteFromStoreCommand request, CancellationToken cancellationToken)
	{
		return await _productService.ReceiveDeleteFromStoreAsync(request.ProductId, request.StoreCode, cancellationToken);
	}
}
