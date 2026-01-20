using MediatR;
using RetailManagementSystem.Domain.Entities;

namespace RetailManagementSystem.Application.UseCases.Store.Queries;

/// <summary>
/// Query to get all products in a store
/// </summary>
public record GetAllProductsQuery : IRequest<IEnumerable<Product>>;
