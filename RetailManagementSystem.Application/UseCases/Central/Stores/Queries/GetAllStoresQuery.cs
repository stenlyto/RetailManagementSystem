using MediatR;
using RetailManagementSystem.Domain.Entities;
using StoreEntity = RetailManagementSystem.Domain.Entities.Store;

namespace RetailManagementSystem.Application.UseCases.Central.Stores.Queries;

/// <summary>
/// Query to get all stores
/// </summary>
public record GetAllStoresQuery : IRequest<IEnumerable<StoreEntity>>;

