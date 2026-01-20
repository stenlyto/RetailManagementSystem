using Microsoft.Extensions.Logging;
using RetailManagementSystem.Domain.Entities;
using RetailManagementSystem.Domain.Repositories;
using RetailManagementSystem.Domain.Services;

namespace RetailManagementSystem.Infrastructure.Services;

public class CentralProductService : ICentralProductService
{
	private readonly ICentralProductRepository _productRepository;
	private readonly IStoreRepository _storeRepository;
	private readonly IStoreSyncService _syncService;
	private readonly ILogger<CentralProductService> _logger;

	public CentralProductService(
		ICentralProductRepository productRepository,
		IStoreRepository storeRepository,
		IStoreSyncService syncService,
		ILogger<CentralProductService> logger)
	{
		_productRepository = productRepository;
		_storeRepository = storeRepository;
		_syncService = syncService;
		_logger = logger;
	}

	public async Task<IEnumerable<CentralProduct>> GetAllProductsAsync(CancellationToken cancellationToken = default)
	{
		return await _productRepository.GetAllAsync(cancellationToken);
	}

	public async Task<IEnumerable<CentralProduct>> GetProductsByStoreAsync(Guid storeId, CancellationToken cancellationToken = default)
	{
		return await _productRepository.GetByStoreIdAsync(storeId, cancellationToken);
	}

	public async Task<CentralProduct?> GetProductByIdAsync(Guid id, CancellationToken cancellationToken = default)
	{
		return await _productRepository.GetByIdAsync(id, cancellationToken);
	}

	public async Task<CentralProduct> CreateProductForStoresAsync(CentralProduct product, IEnumerable<Guid> storeIds, CancellationToken cancellationToken = default)
	{
		// Validate all stores exist
		var stores = new List<Store>();
		foreach (var storeId in storeIds)
		{
			var store = await _storeRepository.GetByIdAsync(storeId, cancellationToken)
				?? throw new InvalidOperationException($"Store with ID {storeId} not found");
			stores.Add(store);
		}

		// Add store associations
		foreach (var store in stores)
		{
			product.AddToStore(store.Id, createdFromCentral: true);
		}

		await _productRepository.AddAsync(product, cancellationToken);
		_logger.LogInformation("Created product {ProductId} in Central for {StoreCount} stores", product.Id, stores.Count);

		// Reload to get store navigation properties
		product = (await _productRepository.GetByIdWithStoresAsync(product.Id, cancellationToken))!;

		// Sync to all target stores via Kafka
		foreach (var store in stores)
		{
			var synced = await _syncService.PushProductToStoreAsync(product, store, cancellationToken);
			if (!synced)
			{
				_logger.LogWarning("Failed to publish sync event for product {ProductId} to store {StoreCode}",
					product.Id, store.Code);
			}
		}

		return product;
	}

	public async Task<CentralProduct?> UpdateProductAsync(CentralProduct product, CancellationToken cancellationToken = default)
	{
		var existingProduct = await _productRepository.GetByIdAsync(product.Id, cancellationToken);
		if (existingProduct == null)
		{
			return null;
		}

		var updatedProduct = await _productRepository.UpdateAsync(product, cancellationToken);
		_logger.LogInformation("Updated product {ProductId} in Central", updatedProduct.Id);

		// Sync to all associated stores via Kafka
		foreach (var storeProduct in updatedProduct.StoreProducts)
		{
			if (storeProduct.Store != null)
			{
				var synced = await _syncService.PushProductToStoreAsync(updatedProduct, storeProduct.Store, cancellationToken);
				if (!synced)
				{
					_logger.LogWarning("Failed to publish sync event for updated product {ProductId} to store {StoreCode}",
						updatedProduct.Id, storeProduct.Store.Code);
				}
			}
		}

		return updatedProduct;
	}

	public async Task<bool> DeleteProductAsync(Guid id, CancellationToken cancellationToken = default)
	{
		var product = await _productRepository.GetByIdAsync(id, cancellationToken);
		if (product == null)
		{
			return false;
		}

		// Get associated stores before deletion
		var associatedStores = product.StoreProducts
			.Where(sp => sp.Store != null)
			.Select(sp => sp.Store!)
			.ToList();

		await _productRepository.DeleteAsync(id, cancellationToken);
		_logger.LogInformation("Deleted product {ProductId} from Central", id);

		// Sync deletion to all associated stores via Kafka
		foreach (var store in associatedStores)
		{
			var synced = await _syncService.DeleteProductFromStoreAsync(id, store, cancellationToken);
			if (!synced)
			{
				_logger.LogWarning("Failed to publish delete event for product {ProductId} to store {StoreCode}",
					id, store.Code);
			}
		}

		return true;
	}

	public async Task<CentralProduct?> AddProductToStoreAsync(Guid productId, Guid storeId, CancellationToken cancellationToken = default)
	{
		var product = await _productRepository.GetByIdAsync(productId, cancellationToken);
		if (product == null)
		{
			return null;
		}

		var store = await _storeRepository.GetByIdAsync(storeId, cancellationToken);
		if (store == null)
		{
			throw new InvalidOperationException($"Store with ID {storeId} not found");
		}

		// Check if already associated
		if (await _productRepository.IsProductInStoreAsync(productId, storeId, cancellationToken))
		{
			_logger.LogInformation("Product {ProductId} is already in store {StoreCode}", productId, store.Code);
			return product;
		}

		// Add association
		await _productRepository.AddProductToStoreAsync(productId, storeId, createdFromCentral: true, cancellationToken);
		_logger.LogInformation("Added product {ProductId} to store {StoreCode}", productId, store.Code);

		// Reload product with updated associations
		product = await _productRepository.GetByIdAsync(productId, cancellationToken);

		// Sync to the store via Kafka
		var synced = await _syncService.PushProductToStoreAsync(product!, store, cancellationToken);
		if (!synced)
		{
			_logger.LogWarning("Failed to publish sync event for product {ProductId} to store {StoreCode}",
				productId, store.Code);
		}

		return product;
	}

	public async Task<bool> RemoveProductFromStoreAsync(Guid productId, Guid storeId, CancellationToken cancellationToken = default)
	{
		var product = await _productRepository.GetByIdAsync(productId, cancellationToken);
		if (product == null)
		{
			return false;
		}

		var store = await _storeRepository.GetByIdAsync(storeId, cancellationToken);
		if (store == null)
		{
			return false;
		}

		// Check if association exists
		if (!await _productRepository.IsProductInStoreAsync(productId, storeId, cancellationToken))
		{
			_logger.LogInformation("Product {ProductId} is not in store {StoreCode}", productId, store.Code);
			return true;
		}

		// Remove association
		await _productRepository.RemoveProductFromStoreAsync(productId, storeId, cancellationToken);
		_logger.LogInformation("Removed product {ProductId} from store {StoreCode}", productId, store.Code);

		// Sync deletion to the store via Kafka
		var synced = await _syncService.DeleteProductFromStoreAsync(productId, store, cancellationToken);
		if (!synced)
		{
			_logger.LogWarning("Failed to publish delete event for product {ProductId} to store {StoreCode}",
				productId, store.Code);
		}

		return true;
	}

	public async Task<CentralProduct> ReceiveProductFromStoreAsync(CentralProduct product, string storeCode, CancellationToken cancellationToken = default)
	{
		var sourceStore = await _storeRepository.GetByCodeAsync(storeCode, cancellationToken)
			?? throw new InvalidOperationException($"Store with code {storeCode} not found");

		var existingProduct = await _productRepository.GetByIdAsync(product.Id, cancellationToken);

		CentralProduct centralProduct;

		if (existingProduct != null)
		{
			existingProduct.Update(product.Name, product.Description, product.Price, product.MinPrice);

			// Ensure store association exists
			if (!existingProduct.IsInStore(sourceStore.Id))
			{
				await _productRepository.AddProductToStoreAsync(product.Id, sourceStore.Id, createdFromCentral: false, cancellationToken);
			}

			await _productRepository.UpdateAsync(existingProduct, cancellationToken);
			_logger.LogInformation("Updated product {ProductId} from store {StoreCode} sync", product.Id, storeCode);

			centralProduct = (await _productRepository.GetByIdAsync(product.Id, cancellationToken))!;
		}
		else
		{
			product.AddToStore(sourceStore.Id, createdFromCentral: false);
			await _productRepository.AddAsync(product, cancellationToken);

			_logger.LogInformation("Created product {ProductId} from store {StoreCode} sync", product.Id, storeCode);

			centralProduct = (await _productRepository.GetByIdAsync(product.Id, cancellationToken))!;
		}

		// Sync the updated product to all OTHER stores (excluding the source store that sent the update)
		var otherStores = centralProduct!.StoreProducts
			.Where(sp => sp.StoreId != sourceStore.Id && sp.Store != null)
			.Select(sp => sp.Store!)
			.ToList();

		foreach (var otherStore in otherStores)
		{
			var synced = await _syncService.PushProductToStoreAsync(centralProduct, otherStore, cancellationToken);
			if (!synced)
			{
				_logger.LogWarning("Failed to propagate product {ProductId} update to store {StoreCode}",
					centralProduct.Id, otherStore.Code);
			}
			else
			{
				_logger.LogInformation("Propagated product {ProductId} update to store {StoreCode}",
					centralProduct.Id, otherStore.Code);
			}
		}

		return centralProduct;
	}

	public async Task<bool> ReceiveDeleteFromStoreAsync(Guid productId, string storeCode, CancellationToken cancellationToken = default)
	{
		var store = await _storeRepository.GetByCodeAsync(storeCode, cancellationToken);
		if (store == null)
		{
			_logger.LogWarning("Received delete for product {ProductId} from unknown store {StoreCode}", productId, storeCode);
			return false;
		}

		var isInStore = await _productRepository.IsProductInStoreAsync(productId, store.Id, cancellationToken);
		if (!isInStore)
		{
			_logger.LogInformation("Product {ProductId} is not associated with store {StoreCode} (already removed)", productId, storeCode);
			return true;
		}

		await _productRepository.RemoveProductFromStoreAsync(productId, store.Id, cancellationToken);
		_logger.LogInformation("Removed product {ProductId} association with store {StoreCode} (synced from store)", productId, storeCode);

		// If product has no more store associations, delete it entirely
		var product = await _productRepository.GetByIdAsync(productId, cancellationToken);
		if (product != null && !product.StoreProducts.Any())
		{
			await _productRepository.DeleteAsync(productId, cancellationToken);
			_logger.LogInformation("Deleted product {ProductId} from Central as it has no more store associations", productId);
		}

		return true;
	}
}
