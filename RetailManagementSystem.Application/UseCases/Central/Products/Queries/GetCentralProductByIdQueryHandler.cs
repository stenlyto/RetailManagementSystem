using MediatR;
using RetailManagementSystem.Domain.Entities;
using RetailManagementSystem.Domain.Services;

namespace RetailManagementSystem.Application.UseCases.Central.Products.Queries;

public class GetCentralProductByIdQueryHandler : IRequestHandler<GetCentralProductByIdQuery, CentralProduct?>
{
	private readonly ICentralProductService _productService;

	public GetCentralProductByIdQueryHandler(ICentralProductService productService)
	{
		_productService = productService;
	}

	public async Task<CentralProduct?> Handle(GetCentralProductByIdQuery request, CancellationToken cancellationToken)
	{
		return await _productService.GetProductByIdAsync(request.Id, cancellationToken);
	}
}
