using RetailManagementSystem.Domain.Entities;

namespace RetailManagementSystem.Domain.Repositories;

public interface IProductRepository
{
	Task<IEnumerable<Product>> GetAllAsync(CancellationToken cancellationToken = default);
	Task<Product?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
	Task<Product> AddAsync(Product product, CancellationToken cancellationToken = default);
	Task<Product> UpdateAsync(Product product, CancellationToken cancellationToken = default);
	Task<bool> DeleteAsync(Guid id, CancellationToken cancellationToken = default);
}
