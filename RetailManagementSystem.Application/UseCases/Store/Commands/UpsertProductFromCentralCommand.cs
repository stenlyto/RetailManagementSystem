using MediatR;
using RetailManagementSystem.Domain.Entities;

namespace RetailManagementSystem.Application.UseCases.Store.Commands;

/// <summary>
/// Command to upsert a product received from Central (no sync back).
/// For create: all fields are required.
/// For update: only Id is required, other fields are optional.
/// </summary>
public record UpsertProductFromCentralCommand(
	Guid Id,
	string? Name = null,
	string? Description = null,
	decimal? Price = null,
	decimal? MinPrice = null,
	DateTime? CreatedOn = null,
	DateTime? UpdatedOn = null) : IRequest<Product>;
