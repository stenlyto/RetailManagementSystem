using MediatR;
using RetailManagementSystem.Domain.Entities;

namespace RetailManagementSystem.Application.UseCases.Central.Products.Queries;

/// <summary>
/// Query to get a product by ID from Central
/// </summary>
public record GetCentralProductByIdQuery(Guid Id) : IRequest<CentralProduct?>;
