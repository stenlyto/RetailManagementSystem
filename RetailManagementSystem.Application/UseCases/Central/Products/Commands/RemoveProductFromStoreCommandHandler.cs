using MediatR;
using RetailManagementSystem.Domain.Services;

namespace RetailManagementSystem.Application.UseCases.Central.Products.Commands;

public class RemoveProductFromStoreCommandHandler : IRequestHandler<RemoveProductFromStoreCommand, bool>
{
	private readonly ICentralProductService _productService;

	public RemoveProductFromStoreCommandHandler(ICentralProductService productService)
	{
		_productService = productService;
	}

	public async Task<bool> Handle(RemoveProductFromStoreCommand request, CancellationToken cancellationToken)
	{
		return await _productService.RemoveProductFromStoreAsync(request.ProductId, request.StoreId, cancellationToken);
	}
}
