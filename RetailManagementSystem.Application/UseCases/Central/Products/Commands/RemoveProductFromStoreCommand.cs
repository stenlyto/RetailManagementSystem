using MediatR;

namespace RetailManagementSystem.Application.UseCases.Central.Products.Commands;

/// <summary>
/// Command to remove a product from a store
/// </summary>
public record RemoveProductFromStoreCommand(Guid ProductId, Guid StoreId) : IRequest<bool>;
