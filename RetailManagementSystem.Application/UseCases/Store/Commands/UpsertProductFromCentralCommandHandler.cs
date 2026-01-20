using MediatR;
using RetailManagementSystem.Domain.Entities;
using RetailManagementSystem.Domain.Services;

namespace RetailManagementSystem.Application.UseCases.Store.Commands;

public class UpsertProductFromCentralCommandHandler : IRequestHandler<UpsertProductFromCentralCommand, Product>
{
	private readonly IProductService _productService;

	public UpsertProductFromCentralCommandHandler(IProductService productService)
	{
		_productService = productService;
	}

	public async Task<Product> Handle(UpsertProductFromCentralCommand request, CancellationToken cancellationToken)
	{
		var existingProduct = await _productService.GetProductByIdAsync(request.Id, cancellationToken);

		if (existingProduct != null)
		{
			var product = new Product
			{
				Id = request.Id,
				Name = request.Name ?? existingProduct.Name,
				Description = request.Description ?? existingProduct.Description,
				Price = request.Price ?? existingProduct.Price,
				MinPrice = request.MinPrice ?? existingProduct.MinPrice,
				CreatedOn = existingProduct.CreatedOn,
				UpdatedOn = request.UpdatedOn ?? DateTime.UtcNow
			};

			return await _productService.UpsertFromCentralAsync(product, cancellationToken);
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
			var product = new Product
			{
				Id = request.Id,
				Name = request.Name,
				Description = request.Description,
				Price = request.Price.Value,
				MinPrice = request.MinPrice.Value,
				CreatedOn = request.CreatedOn ?? now,
				UpdatedOn = request.UpdatedOn ?? now
			};

			return await _productService.UpsertFromCentralAsync(product, cancellationToken);
		}
	}
}
