using MediatR;
using RetailManagementSystem.Domain.Entities;
using RetailManagementSystem.Domain.Services;

namespace RetailManagementSystem.Application.UseCases.Central.Products.Queries;

public class GetAllCentralProductsQueryHandler : IRequestHandler<GetAllCentralProductsQuery, IEnumerable<CentralProduct>>
{
	private readonly ICentralProductService _productService;

	public GetAllCentralProductsQueryHandler(ICentralProductService productService)
	{
		_productService = productService;
	}

	public async Task<IEnumerable<CentralProduct>> Handle(GetAllCentralProductsQuery request, CancellationToken cancellationToken)
	{
		return await _productService.GetAllProductsAsync(cancellationToken);
	}
}
