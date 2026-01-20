using MediatR;

namespace RetailManagementSystem.Application.UseCases.Central.Products.Commands;

/// <summary>
/// Command to receive a product deletion from a store
/// </summary>
public record ReceiveDeleteFromStoreCommand(Guid ProductId, string StoreCode) : IRequest<bool>;
