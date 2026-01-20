using MediatR;
using RetailManagementSystem.Domain.Entities;
using RetailManagementSystem.Domain.Services;

namespace RetailManagementSystem.Application.UseCases.Central.Products.Commands;

public class CreateCentralProductCommandHandler : IRequestHandler<CreateCentralProductCommand, CentralProduct>
{
	private readonly ICentralProductService _productService;

	public CreateCentralProductCommandHandler(ICentralProductService productService)
	{
		_productService = productService;
	}

	public async Task<CentralProduct> Handle(CreateCentralProductCommand request, CancellationToken cancellationToken)
	{
		var product = CentralProduct.Create(
			request.Name,
			request.Description,
			request.Price,
			request.MinPrice);

		return await _productService.CreateProductForStoresAsync(product, request.StoreIds, cancellationToken);
	}
}
