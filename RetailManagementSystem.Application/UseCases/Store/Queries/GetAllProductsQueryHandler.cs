using MediatR;
using RetailManagementSystem.Domain.Entities;
using RetailManagementSystem.Domain.Services;

namespace RetailManagementSystem.Application.UseCases.Store.Queries;

public class GetAllProductsQueryHandler : IRequestHandler<GetAllProductsQuery, IEnumerable<Product>>
{
	private readonly IProductService _productService;

	public GetAllProductsQueryHandler(IProductService productService)
	{
		_productService = productService;
	}

	public async Task<IEnumerable<Product>> Handle(GetAllProductsQuery request, CancellationToken cancellationToken)
	{
		return await _productService.GetAllProductsAsync(cancellationToken);
	}
}
