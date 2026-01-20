using MediatR;
using RetailManagementSystem.Domain.Entities;
using StoreEntity = RetailManagementSystem.Domain.Entities.Store;
using RetailManagementSystem.Domain.Services;

namespace RetailManagementSystem.Application.UseCases.Central.Stores.Queries;

public class GetStoreByIdQueryHandler : IRequestHandler<GetStoreByIdQuery, StoreEntity?>
{
	private readonly IStoreService _storeService;

	public GetStoreByIdQueryHandler(IStoreService storeService)
	{
		_storeService = storeService;
	}

	public async Task<StoreEntity?> Handle(GetStoreByIdQuery request, CancellationToken cancellationToken)
	{
		return await _storeService.GetStoreByIdAsync(request.Id, cancellationToken);
	}
}

