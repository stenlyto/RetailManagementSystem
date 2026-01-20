using AutoMapper;
using Microsoft.EntityFrameworkCore;
using RetailManagementSystem.Domain.Entities;
using RetailManagementSystem.Domain.Repositories;
using RetailManagementSystem.Infrastructure.Database;
using RetailManagementSystem.Infrastructure.Database.Models;

namespace RetailManagementSystem.Infrastructure.Repositories;

public class CentralProductRepository : ICentralProductRepository
{
	private readonly CentralDbContext _dbContext;
	private readonly IMapper _mapper;

	public CentralProductRepository(CentralDbContext dbContext, IMapper mapper)
	{
		_dbContext = dbContext;
		_mapper = mapper;
	}

	public async Task<IEnumerable<CentralProduct>> GetAllAsync(CancellationToken cancellationToken = default)
	{
		var dbModels = await _dbContext.Products
			.Include(p => p.StoreProducts)
				.ThenInclude(sp => sp.Store)
			.OrderBy(p => p.Name)
			.ToListAsync(cancellationToken);

		return _mapper.Map<IEnumerable<CentralProduct>>(dbModels);
	}

	public async Task<IEnumerable<CentralProduct>> GetByStoreIdAsync(Guid storeId, CancellationToken cancellationToken = default)
	{
		var dbModels = await _dbContext.Products
			.Include(p => p.StoreProducts)
				.ThenInclude(sp => sp.Store)
			.Where(p => p.StoreProducts.Any(sp => sp.StoreId == storeId))
			.OrderBy(p => p.Name)
			.ToListAsync(cancellationToken);

		return _mapper.Map<IEnumerable<CentralProduct>>(dbModels);
	}

	public async Task<CentralProduct?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
	{
		var dbModel = await _dbContext.Products
			.Include(p => p.StoreProducts)
				.ThenInclude(sp => sp.Store)
			.FirstOrDefaultAsync(p => p.Id == id, cancellationToken);

		return dbModel == null ? null : _mapper.Map<CentralProduct>(dbModel);
	}

	public async Task<CentralProduct?> GetByIdWithStoresAsync(Guid id, CancellationToken cancellationToken = default)
	{
		var dbModel = await _dbContext.Products
			.Include(p => p.StoreProducts)
				.ThenInclude(sp => sp.Store)
			.FirstOrDefaultAsync(p => p.Id == id, cancellationToken);

		return dbModel == null ? null : _mapper.Map<CentralProduct>(dbModel);
	}

	public async Task<CentralProduct?> GetByIdAndStoreIdAsync(Guid id, Guid storeId, CancellationToken cancellationToken = default)
	{
		var dbModel = await _dbContext.Products
			.Include(p => p.StoreProducts)
				.ThenInclude(sp => sp.Store)
			.FirstOrDefaultAsync(p => p.Id == id && p.StoreProducts.Any(sp => sp.StoreId == storeId), cancellationToken);

		return dbModel == null ? null : _mapper.Map<CentralProduct>(dbModel);
	}

	public async Task<CentralProduct> AddAsync(CentralProduct product, CancellationToken cancellationToken = default)
	{
		var dbModel = _mapper.Map<CentralProductDbModel>(product);

		// Add store products separately
		foreach (var storeProduct in product.StoreProducts)
		{
			dbModel.StoreProducts.Add(new StoreProductDbModel
			{
				StoreId = storeProduct.StoreId,
				ProductId = product.Id,
				CreatedFromCentral = storeProduct.CreatedFromCentral,
				CreatedOn = storeProduct.CreatedOn
			});
		}

		_dbContext.Products.Add(dbModel);
		await _dbContext.SaveChangesAsync(cancellationToken);

		return _mapper.Map<CentralProduct>(dbModel);
	}

	public async Task<CentralProduct> UpdateAsync(CentralProduct product, CancellationToken cancellationToken = default)
	{
		var dbModel = await _dbContext.Products
			.Include(p => p.StoreProducts)
			.FirstOrDefaultAsync(p => p.Id == product.Id, cancellationToken);

		if (dbModel == null)
		{
			throw new InvalidOperationException($"Product with ID {product.Id} not found");
		}

		dbModel.Name = product.Name;
		dbModel.Description = product.Description;
		dbModel.Price = product.Price;
		dbModel.MinPrice = product.MinPrice;
		dbModel.UpdatedOn = product.UpdatedOn;

		await _dbContext.SaveChangesAsync(cancellationToken);

		// Reload with includes
		dbModel = await _dbContext.Products
			.Include(p => p.StoreProducts)
				.ThenInclude(sp => sp.Store)
			.FirstOrDefaultAsync(p => p.Id == product.Id, cancellationToken);

		return _mapper.Map<CentralProduct>(dbModel);
	}

	public async Task<bool> DeleteAsync(Guid id, CancellationToken cancellationToken = default)
	{
		var dbModel = await _dbContext.Products
			.Include(p => p.StoreProducts)
			.FirstOrDefaultAsync(p => p.Id == id, cancellationToken);

		if (dbModel == null)
		{
			return false;
		}

		_dbContext.Products.Remove(dbModel);
		await _dbContext.SaveChangesAsync(cancellationToken);
		return true;
	}

	public async Task AddProductToStoreAsync(Guid productId, Guid storeId, bool createdFromCentral, CancellationToken cancellationToken = default)
	{
		var exists = await _dbContext.StoreProducts
			.AnyAsync(sp => sp.ProductId == productId && sp.StoreId == storeId, cancellationToken);

		if (!exists)
		{
			var storeProductDbModel = new StoreProductDbModel
			{
				StoreId = storeId,
				ProductId = productId,
				CreatedFromCentral = createdFromCentral,
				CreatedOn = DateTime.UtcNow
			};
			_dbContext.StoreProducts.Add(storeProductDbModel);
			await _dbContext.SaveChangesAsync(cancellationToken);
		}
	}

	public async Task RemoveProductFromStoreAsync(Guid productId, Guid storeId, CancellationToken cancellationToken = default)
	{
		var storeProductDbModel = await _dbContext.StoreProducts
			.FirstOrDefaultAsync(sp => sp.ProductId == productId && sp.StoreId == storeId, cancellationToken);

		if (storeProductDbModel != null)
		{
			_dbContext.StoreProducts.Remove(storeProductDbModel);
			await _dbContext.SaveChangesAsync(cancellationToken);
		}
	}

	public async Task<bool> IsProductInStoreAsync(Guid productId, Guid storeId, CancellationToken cancellationToken = default)
	{
		return await _dbContext.StoreProducts
			.AnyAsync(sp => sp.ProductId == productId && sp.StoreId == storeId, cancellationToken);
	}
}
