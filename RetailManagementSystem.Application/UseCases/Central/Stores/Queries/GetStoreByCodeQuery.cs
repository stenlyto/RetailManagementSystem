using MediatR;
using RetailManagementSystem.Domain.Entities;
using StoreEntity = RetailManagementSystem.Domain.Entities.Store;

namespace RetailManagementSystem.Application.UseCases.Central.Stores.Queries;

/// <summary>
/// Query to get a store by code
/// </summary>
public record GetStoreByCodeQuery(string Code) : IRequest<StoreEntity?>;

