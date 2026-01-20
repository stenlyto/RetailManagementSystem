using MediatR;
using RetailManagementSystem.Domain.Entities;

namespace RetailManagementSystem.Application.UseCases.Central.Products.Commands;

/// <summary>
/// Command to receive a product sync from a store.
/// For create: all fields are required.
/// For update: only ProductId and StoreCode are required, other fields are optional.
/// </summary>
public record ReceiveProductFromStoreCommand(
	Guid ProductId,
	string StoreCode,
	string? Name = null,
	string? Description = null,
	decimal? Price = null,
	decimal? MinPrice = null,
	DateTime? CreatedOn = null,
	DateTime? UpdatedOn = null) : IRequest<CentralProduct>;
