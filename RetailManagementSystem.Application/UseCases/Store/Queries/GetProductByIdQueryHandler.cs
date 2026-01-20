using MediatR;
using RetailManagementSystem.Domain.Entities;
using RetailManagementSystem.Domain.Services;

namespace RetailManagementSystem.Application.UseCases.Store.Queries;

public class GetProductByIdQueryHandler : IRequestHandler<GetProductByIdQuery, Product?>
{
	private readonly IProductService _productService;

	public GetProductByIdQueryHandler(IProductService productService)
	{
		_productService = productService;
	}

	public async Task<Product?> Handle(GetProductByIdQuery request, CancellationToken cancellationToken)
	{
		return await _productService.GetProductByIdAsync(request.Id, cancellationToken);
	}
}
