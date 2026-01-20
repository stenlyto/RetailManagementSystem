using MediatR;

namespace RetailManagementSystem.Application.UseCases.Central.Products.Commands;

/// <summary>
/// Command to delete a product from Central and all associated stores
/// </summary>
public record DeleteCentralProductCommand(Guid Id) : IRequest<bool>;
