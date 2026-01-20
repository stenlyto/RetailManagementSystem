using MediatR;
using RetailManagementSystem.Domain.Entities;
using RetailManagementSystem.Domain.Services;

namespace RetailManagementSystem.Application.UseCases.Central.Products.Commands;

public class AddProductToStoreCommandHandler : IRequestHandler<AddProductToStoreCommand, CentralProduct?>
{
	private readonly ICentralProductService _productService;

	public AddProductToStoreCommandHandler(ICentralProductService productService)
	{
		_productService = productService;
	}

	public async Task<CentralProduct?> Handle(AddProductToStoreCommand request, CancellationToken cancellationToken)
	{
		return await _productService.AddProductToStoreAsync(request.ProductId, request.StoreId, cancellationToken);
	}
}
