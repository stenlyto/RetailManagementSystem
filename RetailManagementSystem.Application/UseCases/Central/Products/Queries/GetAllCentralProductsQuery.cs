using MediatR;
using RetailManagementSystem.Domain.Entities;

namespace RetailManagementSystem.Application.UseCases.Central.Products.Queries;

/// <summary>
/// Query to get all products in Central
/// </summary>
public record GetAllCentralProductsQuery : IRequest<IEnumerable<CentralProduct>>;
