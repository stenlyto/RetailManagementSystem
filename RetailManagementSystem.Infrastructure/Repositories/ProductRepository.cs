using AutoMapper;
using Microsoft.EntityFrameworkCore;
using RetailManagementSystem.Domain.Entities;
using RetailManagementSystem.Domain.Repositories;
using RetailManagementSystem.Infrastructure.Database;
using RetailManagementSystem.Infrastructure.Database.Models;

namespace RetailManagementSystem.Infrastructure.Repositories;

public class ProductRepository : IProductRepository
{
	private readonly StoreDbContext _dbContext;
	private readonly IMapper _mapper;

	public ProductRepository(StoreDbContext dbContext, IMapper mapper)
	{
		_dbContext = dbContext;
		_mapper = mapper;
	}

	public async Task<IEnumerable<Product>> GetAllAsync(CancellationToken cancellationToken = default)
	{
		var dbModels = await _dbContext.Products
			.OrderBy(p => p.Name)
			.ToListAsync(cancellationToken);

		return _mapper.Map<IEnumerable<Product>>(dbModels);
	}

	public async Task<Product?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
	{
		var dbModel = await _dbContext.Products.FindAsync([id], cancellationToken);
		return dbModel == null ? null : _mapper.Map<Product>(dbModel);
	}

	public async Task<Product> AddAsync(Product product, CancellationToken cancellationToken = default)
	{
		var dbModel = _mapper.Map<ProductDbModel>(product);
		_dbContext.Products.Add(dbModel);
		await _dbContext.SaveChangesAsync(cancellationToken);
		return _mapper.Map<Product>(dbModel);
	}

	public async Task<Product> UpdateAsync(Product product, CancellationToken cancellationToken = default)
	{
		var dbModel = await _dbContext.Products.FindAsync([product.Id], cancellationToken);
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
		return _mapper.Map<Product>(dbModel);
	}

	public async Task<bool> DeleteAsync(Guid id, CancellationToken cancellationToken = default)
	{
		var dbModel = await _dbContext.Products.FindAsync([id], cancellationToken);
		if (dbModel == null)
		{
			return false;
		}

		_dbContext.Products.Remove(dbModel);
		await _dbContext.SaveChangesAsync(cancellationToken);
		return true;
	}
}
