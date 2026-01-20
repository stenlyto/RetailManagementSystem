using MediatR;
using RetailManagementSystem.Domain.Services;

namespace RetailManagementSystem.Application.UseCases.Central.Products.Commands;

public class DeleteCentralProductCommandHandler : IRequestHandler<DeleteCentralProductCommand, bool>
{
	private readonly ICentralProductService _productService;

	public DeleteCentralProductCommandHandler(ICentralProductService productService)
	{
		_productService = productService;
	}

	public async Task<bool> Handle(DeleteCentralProductCommand request, CancellationToken cancellationToken)
	{
		return await _productService.DeleteProductAsync(request.Id, cancellationToken);
	}
}
