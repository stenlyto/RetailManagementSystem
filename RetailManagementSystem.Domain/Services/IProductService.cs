using RetailManagementSystem.Domain.Entities;

namespace RetailManagementSystem.Domain.Services;

/// <summary>
/// Domain service for managing products in a Store application
/// </summary>
public interface IProductService
{
	Task<IEnumerable<Product>> GetAllProductsAsync(CancellationToken cancellationToken = default);
	Task<Product?> GetProductByIdAsync(Guid id, CancellationToken cancellationToken = default);
	Task<Product> CreateProductAsync(Product product, CancellationToken cancellationToken = default);
	Task<Product?> UpdateProductAsync(Product product, CancellationToken cancellationToken = default);
	Task<bool> DeleteProductAsync(Guid id, CancellationToken cancellationToken = default);

	/// <summary>
	/// Upsert a product received from Central (no sync back to Central)
	/// </summary>
	Task<Product> UpsertFromCentralAsync(Product product, CancellationToken cancellationToken = default);
}
