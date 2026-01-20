using MediatR;
using RetailManagementSystem.Domain.Entities;
using StoreEntity = RetailManagementSystem.Domain.Entities.Store;
using RetailManagementSystem.Domain.Services;

namespace RetailManagementSystem.Application.UseCases.Central.Stores.Commands;

public class UpdateStoreCommandHandler : IRequestHandler<UpdateStoreCommand, StoreEntity?>
{
	private readonly IStoreService _storeService;

	public UpdateStoreCommandHandler(IStoreService storeService)
	{
		_storeService = storeService;
	}

	public async Task<StoreEntity?> Handle(UpdateStoreCommand request, CancellationToken cancellationToken)
	{
		var store = new StoreEntity
		{
			Id = request.Id,
			Code = request.Code,
			Name = request.Name,
			ApiUrl = request.ApiUrl,
			IsActive = request.IsActive
		};

		return await _storeService.UpdateStoreAsync(store, cancellationToken);
	}
}

