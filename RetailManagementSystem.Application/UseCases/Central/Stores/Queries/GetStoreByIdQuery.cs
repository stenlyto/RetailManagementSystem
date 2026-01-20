using MediatR;
using RetailManagementSystem.Domain.Entities;
using StoreEntity = RetailManagementSystem.Domain.Entities.Store;

namespace RetailManagementSystem.Application.UseCases.Central.Stores.Queries;

/// <summary>
/// Query to get a store by ID
/// </summary>
public record GetStoreByIdQuery(Guid Id) : IRequest<StoreEntity?>;

