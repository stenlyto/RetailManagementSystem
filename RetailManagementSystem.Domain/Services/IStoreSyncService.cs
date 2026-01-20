using RetailManagementSystem.Domain.Entities;

namespace RetailManagementSystem.Domain.Services;

/// <summary>
/// Domain service for syncing products from Central to Store
/// </summary>
public interface IStoreSyncService
{
	Task<bool> PushProductToStoreAsync(CentralProduct product, Store store, CancellationToken cancellationToken = default);
	Task<bool> DeleteProductFromStoreAsync(Guid productId, Store store, CancellationToken cancellationToken = default);
}
