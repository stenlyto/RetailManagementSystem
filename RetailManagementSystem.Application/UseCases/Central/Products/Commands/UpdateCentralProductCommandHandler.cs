using MediatR;
using RetailManagementSystem.Domain.Entities;
using RetailManagementSystem.Domain.Services;

namespace RetailManagementSystem.Application.UseCases.Central.Products.Commands;

public class UpdateCentralProductCommandHandler : IRequestHandler<UpdateCentralProductCommand, CentralProduct?>
{
	private readonly ICentralProductService _productService;

	public UpdateCentralProductCommandHandler(ICentralProductService productService)
	{
		_productService = productService;
	}

	public async Task<CentralProduct?> Handle(UpdateCentralProductCommand request, CancellationToken cancellationToken)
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
