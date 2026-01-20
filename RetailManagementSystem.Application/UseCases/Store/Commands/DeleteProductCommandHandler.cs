using MediatR;
using RetailManagementSystem.Domain.Services;

namespace RetailManagementSystem.Application.UseCases.Store.Commands;

public class DeleteProductCommandHandler : IRequestHandler<DeleteProductCommand, bool>
{
	private readonly IProductService _productService;

	public DeleteProductCommandHandler(IProductService productService)
	{
		_productService = productService;
	}

	public async Task<bool> Handle(DeleteProductCommand request, CancellationToken cancellationToken)
	{
		return await _productService.DeleteProductAsync(request.Id, cancellationToken);
	}
}
