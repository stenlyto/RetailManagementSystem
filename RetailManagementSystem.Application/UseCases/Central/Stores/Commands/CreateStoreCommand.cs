using MediatR;
using RetailManagementSystem.Domain.Entities;
using StoreEntity = RetailManagementSystem.Domain.Entities.Store;

namespace RetailManagementSystem.Application.UseCases.Central.Stores.Commands;

/// <summary>
/// Command to create a new store
/// </summary>
public record CreateStoreCommand(
	string Code,
	string Name,
	string ApiUrl) : IRequest<StoreEntity>;

