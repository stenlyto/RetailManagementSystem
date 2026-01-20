using MediatR;
using RetailManagementSystem.Domain.Entities;

namespace RetailManagementSystem.Application.UseCases.Store.Commands;

/// <summary>
/// Command to update an existing product
/// </summary>
public record UpdateProductCommand(
	Guid Id,
	string? Name,
	string? Description,
	decimal? Price,
	decimal? MinPrice) : IRequest<Product?>;
