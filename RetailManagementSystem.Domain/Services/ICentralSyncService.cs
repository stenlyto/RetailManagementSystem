using RetailManagementSystem.Domain.Entities;

namespace RetailManagementSystem.Domain.Services;

/// <summary>
/// Domain service for syncing products from Store to Central
/// </summary>
public interface ICentralSyncService
{
	Task<bool> SyncProductToCentralAsync(Product product, CancellationToken cancellationToken = default);
	Task<bool> DeleteProductFromCentralAsync(Guid productId, CancellationToken cancellationToken = default);
}
