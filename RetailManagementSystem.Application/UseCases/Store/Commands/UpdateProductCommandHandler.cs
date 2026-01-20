using MediatR;
using RetailManagementSystem.Domain.Entities;
using RetailManagementSystem.Domain.Services;

namespace RetailManagementSystem.Application.UseCases.Store.Commands;

public class UpdateProductCommandHandler : IRequestHandler<UpdateProductCommand, Product?>
{
	private readonly IProductService _productService;

	public UpdateProductCommandHandler(IProductService productService)
	{
		_productService = productService;
	}

	public async Task<Product?> Handle(UpdateProductCommand request, CancellationToken cancellationToken)
	{
		var existingProduct = await _productService.GetProductByIdAsync(request.Id, cancellationToken);
		if (existingProduct == null)
		{
			return null;
		}

		existingProduct.Update(
			request.Name,
			request.Description,
			request.Price,
			request.MinPrice);

		return await _productService.UpdateProductAsync(existingProduct, cancellationToken);
	}
}
