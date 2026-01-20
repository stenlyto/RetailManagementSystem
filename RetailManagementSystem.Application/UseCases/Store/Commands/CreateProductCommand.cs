using MediatR;
using RetailManagementSystem.Domain.Entities;

namespace RetailManagementSystem.Application.UseCases.Store.Commands;

/// <summary>
/// Command to create a new product in a store
/// </summary>
public record CreateProductCommand(
	string Name,
	string? Description,
	decimal Price,
	decimal MinPrice) : IRequest<Product>;
