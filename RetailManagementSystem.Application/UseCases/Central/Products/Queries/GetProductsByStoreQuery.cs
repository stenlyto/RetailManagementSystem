using MediatR;
using RetailManagementSystem.Domain.Entities;

namespace RetailManagementSystem.Application.UseCases.Central.Products.Queries;

/// <summary>
/// Query to get all products for a specific store
/// </summary>
public record GetProductsByStoreQuery(Guid StoreId) : IRequest<IEnumerable<CentralProduct>>;
