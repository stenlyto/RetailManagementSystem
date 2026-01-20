using MediatR;
using RetailManagementSystem.Domain.Services;

namespace RetailManagementSystem.Application.UseCases.Central.Stores.Commands;

public class DeleteStoreCommandHandler : IRequestHandler<DeleteStoreCommand, bool>
{
	private readonly IStoreService _storeService;

	public DeleteStoreCommandHandler(IStoreService storeService)
	{
		_storeService = storeService;
	}

	public async Task<bool> Handle(DeleteStoreCommand request, CancellationToken cancellationToken)
	{
		return await _storeService.DeleteStoreAsync(request.Id, cancellationToken);
	}
}

