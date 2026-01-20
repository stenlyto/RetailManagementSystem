using MediatR;
using RetailManagementSystem.Domain.Entities;
using StoreEntity = RetailManagementSystem.Domain.Entities.Store;

namespace RetailManagementSystem.Application.UseCases.Central.Stores.Commands;

/// <summary>
/// Command to update a store
/// </summary>
public record UpdateStoreCommand(
	Guid Id,
	string Code,
	string Name,
	string ApiUrl,
	bool IsActive) : IRequest<StoreEntity?>;

