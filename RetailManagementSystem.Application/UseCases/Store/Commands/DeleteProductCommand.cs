using MediatR;

namespace RetailManagementSystem.Application.UseCases.Store.Commands;

/// <summary>
/// Command to delete a product
/// </summary>
public record DeleteProductCommand(Guid Id) : IRequest<bool>;
