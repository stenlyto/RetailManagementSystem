using RetailManagementSystem.Domain.Entities;

namespace RetailManagementSystem.Domain.Repositories;

public interface ICentralProductRepository
{
	Task<IEnumerable<CentralProduct>> GetAllAsync(CancellationToken cancellationToken = default);
	Task<IEnumerable<CentralProduct>> GetByStoreIdAsync(Guid storeId, CancellationToken cancellationToken = default);
	Task<CentralProduct?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
	Task<CentralProduct?> GetByIdWithStoresAsync(Guid id, CancellationToken cancellationToken = default);
	Task<CentralProduct?> GetByIdAndStoreIdAsync(Guid id, Guid storeId, CancellationToken cancellationToken = default);
	Task<CentralProduct> AddAsync(CentralProduct product, CancellationToken cancellationToken = default);
	Task<CentralProduct> UpdateAsync(CentralProduct product, CancellationToken cancellationToken = default);
	Task<bool> DeleteAsync(Guid id, CancellationToken cancellationToken = default);

	// Store-Product association methods
	Task AddProductToStoreAsync(Guid productId, Guid storeId, bool createdFromCentral, CancellationToken cancellationToken = default);
	Task RemoveProductFromStoreAsync(Guid productId, Guid storeId, CancellationToken cancellationToken = default);
	Task<bool> IsProductInStoreAsync(Guid productId, Guid storeId, CancellationToken cancellationToken = default);
}
