using MediatR;
using RetailManagementSystem.Domain.Entities;
using StoreEntity = RetailManagementSystem.Domain.Entities.Store;
using RetailManagementSystem.Domain.Services;

namespace RetailManagementSystem.Application.UseCases.Central.Stores.Commands;

public class CreateStoreCommandHandler : IRequestHandler<CreateStoreCommand, StoreEntity>
{
	private readonly IStoreService _storeService;

	public CreateStoreCommandHandler(IStoreService storeService)
	{
		_storeService = storeService;
	}

	public async Task<StoreEntity> Handle(CreateStoreCommand request, CancellationToken cancellationToken)
	{
		var store = StoreEntity.Create(request.Code, request.Name, request.ApiUrl);
		return await _storeService.CreateStoreAsync(store, cancellationToken);
	}
}

