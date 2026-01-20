using Microsoft.Extensions.Logging;
using RetailManagementSystem.Domain.Entities;
using RetailManagementSystem.Domain.Repositories;
using RetailManagementSystem.Domain.Services;

namespace RetailManagementSystem.Infrastructure.Services;

public class ProductService : IProductService
{
	private readonly IProductRepository _productRepository;
	private readonly ICentralSyncService _syncService;
	private readonly ILogger<ProductService> _logger;

	public ProductService(
		IProductRepository productRepository,
		ICentralSyncService syncService,
		ILogger<ProductService> logger)
	{
		_productRepository = productRepository;
		_syncService = syncService;
		_logger = logger;
	}

	public async Task<IEnumerable<Product>> GetAllProductsAsync(CancellationToken cancellationToken = default)
	{
		return await _productRepository.GetAllAsync(cancellationToken);
	}

	public async Task<Product?> GetProductByIdAsync(Guid id, CancellationToken cancellationToken = default)
	{
		return await _productRepository.GetByIdAsync(id, cancellationToken);
	}

	public async Task<Product> CreateProductAsync(Product product, CancellationToken cancellationToken = default)
	{
		var createdProduct = await _productRepository.AddAsync(product, cancellationToken);
		_logger.LogInformation("Created product {ProductId} in local store database", createdProduct.Id);

		// Publish to Kafka for async sync to Central
		var synced = await _syncService.SyncProductToCentralAsync(createdProduct, cancellationToken);
		if (!synced)
		{
			_logger.LogWarning("Failed to publish sync event for product {ProductId} to Central", createdProduct.Id);
		}

		return createdProduct;
	}

	public async Task<Product?> UpdateProductAsync(Product product, CancellationToken cancellationToken = default)
	{
		var existingProduct = await _productRepository.GetByIdAsync(product.Id, cancellationToken);
		if (existingProduct == null)
		{
			return null;
		}

		var updatedProduct = await _productRepository.UpdateAsync(product, cancellationToken);
		_logger.LogInformation("Updated product {ProductId} in local store database", updatedProduct.Id);

		// Publish to Kafka for async sync to Central
		var synced = await _syncService.SyncProductToCentralAsync(updatedProduct, cancellationToken);
		if (!synced)
		{
			_logger.LogWarning("Failed to publish sync event for updated product {ProductId} to Central", updatedProduct.Id);
		}

		return updatedProduct;
	}

	public async Task<bool> DeleteProductAsync(Guid id, CancellationToken cancellationToken = default)
	{
		var deleted = await _productRepository.DeleteAsync(id, cancellationToken);
		if (!deleted)
		{
			return false;
		}

		_logger.LogInformation("Deleted product {ProductId} from local store database", id);

		// Publish to Kafka for async sync to Central
		var synced = await _syncService.DeleteProductFromCentralAsync(id, cancellationToken);
		if (!synced)
		{
			_logger.LogWarning("Failed to publish delete event for product {ProductId} to Central", id);
		}

		return true;
	}

	public async Task<Product> UpsertFromCentralAsync(Product product, CancellationToken cancellationToken = default)
	{
		var existingProduct = await _productRepository.GetByIdAsync(product.Id, cancellationToken);

		if (existingProduct != null)
		{
			existingProduct.Update(product.Name, product.Description, product.Price, product.MinPrice);
			var updated = await _productRepository.UpdateAsync(existingProduct, cancellationToken);
			_logger.LogInformation("Updated product {ProductId} from Central push", product.Id);

			return updated;
		}
		else
		{
			var created = await _productRepository.AddAsync(product, cancellationToken);
			_logger.LogInformation("Created product {ProductId} from Central push", product.Id);

			return created;
		}
	}
}
