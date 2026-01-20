using MediatR;
using RetailManagementSystem.Domain.Entities;
using StoreEntity = RetailManagementSystem.Domain.Entities.Store;
using RetailManagementSystem.Domain.Services;

namespace RetailManagementSystem.Application.UseCases.Central.Stores.Queries;

public class GetStoreByCodeQueryHandler : IRequestHandler<GetStoreByCodeQuery, StoreEntity?>
{
	private readonly IStoreService _storeService;

	public GetStoreByCodeQueryHandler(IStoreService storeService)
	{
		_storeService = storeService;
	}

	public async Task<StoreEntity?> Handle(GetStoreByCodeQuery request, CancellationToken cancellationToken)
	{
		return await _storeService.GetStoreByCodeAsync(request.Code, cancellationToken);
	}
}

