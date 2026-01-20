using MediatR;
using RetailManagementSystem.Domain.Entities;
using RetailManagementSystem.Domain.Services;

namespace RetailManagementSystem.Application.UseCases.Central.Products.Queries;

public class GetProductsByStoreQueryHandler : IRequestHandler<GetProductsByStoreQuery, IEnumerable<CentralProduct>>
{
	private readonly ICentralProductService _productService;

	public GetProductsByStoreQueryHandler(ICentralProductService productService)
	{
		_productService = productService;
	}

	public async Task<IEnumerable<CentralProduct>> Handle(GetProductsByStoreQuery request, CancellationToken cancellationToken)
	{
		return await _productService.GetProductsByStoreAsync(request.StoreId, cancellationToken);
	}
}
