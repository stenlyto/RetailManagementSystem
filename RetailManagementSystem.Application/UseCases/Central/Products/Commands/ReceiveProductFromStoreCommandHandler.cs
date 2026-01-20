using MediatR;
using RetailManagementSystem.Domain.Entities;
using RetailManagementSystem.Domain.Services;

namespace RetailManagementSystem.Application.UseCases.Central.Products.Commands;

public class ReceiveProductFromStoreCommandHandler : IRequestHandler<ReceiveProductFromStoreCommand, CentralProduct>
{
	private readonly ICentralProductService _productService;

	public ReceiveProductFromStoreCommandHandler(ICentralProductService productService)
	{
		_productService = productService;
	}

	public async Task<CentralProduct> Handle(ReceiveProductFromStoreCommand request, CancellationToken cancellationToken)
	{
		if (string.IsNullOrWhiteSpace(request.StoreCode))
		{
			throw new ArgumentException("StoreCode is required", nameof(request));
		}

		var existingProduct = await _productService.GetProductByIdAsync(request.ProductId, cancellationToken);
		if (existingProduct != null)
		{
			var product = new CentralProduct
			{
				Id = request.ProductId,
				Name = request.Name ?? existingProduct.Name,
				Description = request.Description ?? existingProduct.Description,
				Price = request.Price ?? existingProduct.Price,
				MinPrice = request.MinPrice ?? existingProduct.MinPrice,
				CreatedOn = existingProduct.CreatedOn,
				UpdatedOn = request.UpdatedOn ?? DateTime.UtcNow
			};

			return await _productService.ReceiveProductFromStoreAsync(product, request.StoreCode, cancellationToken);
		}
		else
		{
			if (string.IsNullOrWhiteSpace(request.Name))
			{
				throw new ArgumentException("Name is required when creating a new product", nameof(request));
			}

			if (request.Price is null)
			{
				throw new ArgumentException("Price is required when creating a new product", nameof(request));
			}

			if (request.MinPrice is null)
			{
				throw new ArgumentException("MinPrice is required when creating a new product", nameof(request));
			}

			var now = DateTime.UtcNow;
			var product = new CentralProduct
			{
				Id = request.ProductId,
				Name = request.Name,
				Description = request.Description,
				Price = request.Price.Value,
				MinPrice = request.MinPrice.Value,
				CreatedOn = request.CreatedOn ?? now,
				UpdatedOn = request.UpdatedOn ?? now
			};

			return await _productService.ReceiveProductFromStoreAsync(product, request.StoreCode, cancellationToken);
		}
	}
}
