using RetailManagementSystem.Domain.Entities;

namespace RetailManagementSystem.Domain.Services;

/// <summary>
/// Domain service for managing stores in the Central application
/// </summary>
public interface IStoreService
{
	Task<IEnumerable<Store>> GetAllStoresAsync(CancellationToken cancellationToken = default);
	Task<Store?> GetStoreByIdAsync(Guid id, CancellationToken cancellationToken = default);
	Task<Store?> GetStoreByCodeAsync(string code, CancellationToken cancellationToken = default);
	Task<Store> CreateStoreAsync(Store store, CancellationToken cancellationToken = default);
	Task<Store?> UpdateStoreAsync(Store store, CancellationToken cancellationToken = default);
	Task<bool> DeleteStoreAsync(Guid id, CancellationToken cancellationToken = default);
}
