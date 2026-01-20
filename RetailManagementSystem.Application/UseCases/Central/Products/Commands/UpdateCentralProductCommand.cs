using MediatR;
using RetailManagementSystem.Domain.Entities;

namespace RetailManagementSystem.Application.UseCases.Central.Products.Commands;

/// <summary>
/// Command to update a product in Central and sync to stores
/// </summary>
public record UpdateCentralProductCommand(
	Guid Id,
	string? Name,
	string? Description,
	decimal? Price,
	decimal? MinPrice) : IRequest<CentralProduct?>;
