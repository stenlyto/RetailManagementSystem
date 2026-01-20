using Microsoft.Extensions.Logging;
using RetailManagementSystem.Domain.Entities;
using RetailManagementSystem.Domain.Repositories;
using RetailManagementSystem.Domain.Services;

namespace RetailManagementSystem.Infrastructure.Services;

public class StoreService : IStoreService
{
	private readonly IStoreRepository _storeRepository;
	private readonly ILogger<StoreService> _logger;

	public StoreService(
		IStoreRepository storeRepository,
		ILogger<StoreService> logger)
	{
		_storeRepository = storeRepository;
		_logger = logger;
	}

	public async Task<IEnumerable<Store>> GetAllStoresAsync(CancellationToken cancellationToken = default)
	{
		return await _storeRepository.GetAllAsync(cancellationToken);
	}

	public async Task<Store?> GetStoreByIdAsync(Guid id, CancellationToken cancellationToken = default)
	{
		return await _storeRepository.GetByIdAsync(id, cancellationToken);
	}

	public async Task<Store?> GetStoreByCodeAsync(string code, CancellationToken cancellationToken = default)
	{
		return await _storeRepository.GetByCodeAsync(code, cancellationToken);
	}

	public async Task<Store> CreateStoreAsync(Store store, CancellationToken cancellationToken = default)
	{
		var createdStore = await _storeRepository.AddAsync(store, cancellationToken);
		_logger.LogInformation("Created store {StoreCode} with ID {StoreId}", store.Code, store.Id);
		return createdStore;
	}

	public async Task<Store?> UpdateStoreAsync(Store store, CancellationToken cancellationToken = default)
	{
		var existingStore = await _storeRepository.GetByIdAsync(store.Id, cancellationToken);
		if (existingStore == null)
		{
			return null;
		}

		var updatedStore = await _storeRepository.UpdateAsync(store, cancellationToken);
		_logger.LogInformation("Updated store {StoreCode}", store.Code);
		return updatedStore;
	}

	public async Task<bool> DeleteStoreAsync(Guid id, CancellationToken cancellationToken = default)
	{
		var store = await _storeRepository.GetByIdAsync(id, cancellationToken);
		if (store == null)
		{
			return false;
		}

		await _storeRepository.DeleteAsync(id, cancellationToken);
		_logger.LogInformation("Deleted store {StoreCode}", store.Code);
		return true;
	}
}
