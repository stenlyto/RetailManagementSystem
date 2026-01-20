using MediatR;
using RetailManagementSystem.Domain.Entities;

namespace RetailManagementSystem.Application.UseCases.Central.Products.Commands;

/// <summary>
/// Command to create a product in Central and sync to stores
/// </summary>
public record CreateCentralProductCommand(
	string Name,
	string? Description,
	decimal Price,
	decimal MinPrice,
	IEnumerable<Guid> StoreIds) : IRequest<CentralProduct>;
