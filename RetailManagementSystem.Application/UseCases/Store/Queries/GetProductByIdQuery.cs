using MediatR;
using RetailManagementSystem.Domain.Entities;

namespace RetailManagementSystem.Application.UseCases.Store.Queries;

/// <summary>
/// Query to get a product by ID
/// </summary>
public record GetProductByIdQuery(Guid Id) : IRequest<Product?>;
