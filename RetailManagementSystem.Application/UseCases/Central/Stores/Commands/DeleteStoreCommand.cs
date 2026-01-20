using MediatR;

namespace RetailManagementSystem.Application.UseCases.Central.Stores.Commands;

/// <summary>
/// Command to delete a store
/// </summary>
public record DeleteStoreCommand(Guid Id) : IRequest<bool>;

