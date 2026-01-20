using MediatR;
using RetailManagementSystem.Domain.Entities;

namespace RetailManagementSystem.Application.UseCases.Central.Products.Commands;

/// <summary>
/// Command to add a product to a store
/// </summary>
public record AddProductToStoreCommand(Guid ProductId, Guid StoreId) : IRequest<CentralProduct?>;
