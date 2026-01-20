using RetailManagementSystem.Domain.Entities;

namespace RetailManagementSystem.Domain.Services;

/// <summary>
/// Domain service for managing products in the Central application
/// </summary>
public interface ICentralProductService
{
	Task<IEnumerable<CentralProduct>> GetAllProductsAsync(CancellationToken cancellationToken = default);
	Task<IEnumerable<CentralProduct>> GetProductsByStoreAsync(Guid storeId, CancellationToken cancellationToken = default);
	Task<CentralProduct?> GetProductByIdAsync(Guid id, CancellationToken cancellationToken = default);

	/// <summary>
	/// Create a product in Central and sync to the target stores
	/// </summary>
	Task<CentralProduct> CreateProductForStoresAsync(CentralProduct product, IEnumerable<Guid> storeIds, CancellationToken cancellationToken = default);

	/// <summary>
	/// Update a product in Central and sync to all associated stores
	/// </summary>
	Task<CentralProduct?> UpdateProductAsync(CentralProduct product, CancellationToken cancellationToken = default);

	/// <summary>
	/// Delete a product from Central and all associated stores
	/// </summary>
	Task<bool> DeleteProductAsync(Guid id, CancellationToken cancellationToken = default);

	/// <summary>
	/// Add a product to a store (creates the association and syncs)
	/// </summary>
	Task<CentralProduct?> AddProductToStoreAsync(Guid productId, Guid storeId, CancellationToken cancellationToken = default);

	/// <summary>
	/// Remove a product from a store (removes the association and syncs deletion)
	/// </summary>
	Task<bool> RemoveProductFromStoreAsync(Guid productId, Guid storeId, CancellationToken cancellationToken = default);

	/// <summary>
	/// Receive a product sync from a store (create or update)
	/// </summary>
	Task<CentralProduct> ReceiveProductFromStoreAsync(CentralProduct product, string storeCode, CancellationToken cancellationToken = default);

	/// <summary>
	/// Receive a product deletion from a store
	/// </summary>
	Task<bool> ReceiveDeleteFromStoreAsync(Guid productId, string storeCode, CancellationToken cancellationToken = default);
}
