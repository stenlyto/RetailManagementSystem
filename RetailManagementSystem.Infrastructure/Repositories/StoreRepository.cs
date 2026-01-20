using AutoMapper;
using Microsoft.EntityFrameworkCore;
using RetailManagementSystem.Domain.Entities;
using RetailManagementSystem.Domain.Repositories;
using RetailManagementSystem.Infrastructure.Database;
using RetailManagementSystem.Infrastructure.Database.Models;

namespace RetailManagementSystem.Infrastructure.Repositories;

public class StoreRepository : IStoreRepository
{
	private readonly CentralDbContext _dbContext;
	private readonly IMapper _mapper;

	public StoreRepository(CentralDbContext dbContext, IMapper mapper)
	{
		_dbContext = dbContext;
		_mapper = mapper;
	}

	public async Task<IEnumerable<Store>> GetAllAsync(CancellationToken cancellationToken = default)
	{
		var dbModels = await _dbContext.Stores
			.OrderBy(s => s.Name)
			.ToListAsync(cancellationToken);

		return _mapper.Map<IEnumerable<Store>>(dbModels);
	}

	public async Task<Store?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
	{
		var dbModel = await _dbContext.Stores.FindAsync([id], cancellationToken);
		return dbModel == null ? null : _mapper.Map<Store>(dbModel);
	}

	public async Task<Store?> GetByCodeAsync(string code, CancellationToken cancellationToken = default)
	{
		var dbModel = await _dbContext.Stores
			.FirstOrDefaultAsync(s => s.Code == code, cancellationToken);

		return dbModel == null ? null : _mapper.Map<Store>(dbModel);
	}

	public async Task<Store> AddAsync(Store store, CancellationToken cancellationToken = default)
	{
		var dbModel = _mapper.Map<StoreDbModel>(store);
		_dbContext.Stores.Add(dbModel);
		await _dbContext.SaveChangesAsync(cancellationToken);
		return _mapper.Map<Store>(dbModel);
	}

	public async Task<Store> UpdateAsync(Store store, CancellationToken cancellationToken = default)
	{
		var dbModel = await _dbContext.Stores.FindAsync([store.Id], cancellationToken);
		if (dbModel == null)
		{
			throw new InvalidOperationException($"Store with ID {store.Id} not found");
		}

		dbModel.Code = store.Code;
		dbModel.Name = store.Name;
		dbModel.ApiUrl = store.ApiUrl;
		dbModel.IsActive = store.IsActive;

		await _dbContext.SaveChangesAsync(cancellationToken);
		return _mapper.Map<Store>(dbModel);
	}

	public async Task<bool> DeleteAsync(Guid id, CancellationToken cancellationToken = default)
	{
		var dbModel = await _dbContext.Stores.FindAsync([id], cancellationToken);
		if (dbModel == null)
		{
			return false;
		}

		_dbContext.Stores.Remove(dbModel);
		await _dbContext.SaveChangesAsync(cancellationToken);
		return true;
	}

	public async Task<bool> AnyAsync(CancellationToken cancellationToken = default)
	{
		return await _dbContext.Stores.AnyAsync(cancellationToken);
	}

	public async Task AddRangeAsync(IEnumerable<Store> stores, CancellationToken cancellationToken = default)
	{
		var dbModels = _mapper.Map<IEnumerable<StoreDbModel>>(stores);
		_dbContext.Stores.AddRange(dbModels);
		await _dbContext.SaveChangesAsync(cancellationToken);
	}
}
