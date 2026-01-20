using MediatR;
using RetailManagementSystem.Domain.Entities;
using StoreEntity = RetailManagementSystem.Domain.Entities.Store;
using RetailManagementSystem.Domain.Services;

namespace RetailManagementSystem.Application.UseCases.Central.Stores.Queries;

public class GetAllStoresQueryHandler : IRequestHandler<GetAllStoresQuery, IEnumerable<StoreEntity>>
{
	private readonly IStoreService _storeService;

	public GetAllStoresQueryHandler(IStoreService storeService)
	{
		_storeService = storeService;
	}

	public async Task<IEnumerable<StoreEntity>> Handle(GetAllStoresQuery request, CancellationToken cancellationToken)
	{
		return await _storeService.GetAllStoresAsync(cancellationToken);
	}
}

