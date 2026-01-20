using RetailManagementSystem.Domain.Entities;

namespace RetailManagementSystem.Domain.Repositories;

public interface IStoreRepository
{
	Task<IEnumerable<Store>> GetAllAsync(CancellationToken cancellationToken = default);
	Task<Store?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
	Task<Store?> GetByCodeAsync(string code, CancellationToken cancellationToken = default);
	Task<Store> AddAsync(Store store, CancellationToken cancellationToken = default);
	Task<Store> UpdateAsync(Store store, CancellationToken cancellationToken = default);
	Task<bool> DeleteAsync(Guid id, CancellationToken cancellationToken = default);
	Task<bool> AnyAsync(CancellationToken cancellationToken = default);
	Task AddRangeAsync(IEnumerable<Store> stores, CancellationToken cancellationToken = default);
}
