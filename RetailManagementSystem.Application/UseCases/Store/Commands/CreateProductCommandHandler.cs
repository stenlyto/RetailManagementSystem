using MediatR;
using RetailManagementSystem.Domain.Entities;
using RetailManagementSystem.Domain.Services;

namespace RetailManagementSystem.Application.UseCases.Store.Commands;

public class CreateProductCommandHandler : IRequestHandler<CreateProductCommand, Product>
{
	private readonly IProductService _productService;

	public CreateProductCommandHandler(IProductService productService)
	{
		_productService = productService;
	}

	public async Task<Product> Handle(CreateProductCommand request, CancellationToken cancellationToken)
	{
		var product = Product.Create(
			request.Name,
			request.Description,
			request.Price,
			request.MinPrice);

		return await _productService.CreateProductAsync(product, cancellationToken);
	}
}
