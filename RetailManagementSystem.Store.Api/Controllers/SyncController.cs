using AutoMapper;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using RetailManagementSystem.Api.Contracts.Requests;
using RetailManagementSystem.Api.Contracts.Responses;
using RetailManagementSystem.Application.UseCases.Store.Commands;
using RetailManagementSystem.Application.UseCases.Store.Queries;

namespace RetailManagementSystem.Store.Api.Controllers;

/// <summary>
/// Endpoint for receiving product pushes from Central
/// </summary>
[ApiController]
[Route("api/[controller]")]
public class SyncController : ControllerBase
{
	private readonly IMediator _mediator;
	private readonly IMapper _mapper;
	private readonly ILogger<SyncController> _logger;

	public SyncController(
		IMediator mediator,
		IMapper mapper,
		ILogger<SyncController> logger)
	{
		_mediator = mediator;
		_mapper = mapper;
		_logger = logger;
	}

	/// <summary>
	/// Receive a product push from Central system
	/// </summary>
	[HttpPost("receive")]
	[ProducesResponseType(typeof(ProductResponse), StatusCodes.Status200OK)]
	[ProducesResponseType(StatusCodes.Status400BadRequest)]
	public async Task<ActionResult<ProductResponse>> ReceiveFromCentral(
		[FromBody] PushProductToStoreRequest request,
		CancellationToken cancellationToken)
	{
		_logger.LogInformation("Receiving product {ProductId} from Central", request.ProductId);

		var command = new UpsertProductFromCentralCommand(
			request.ProductId,
			request.Name,
			request.Description,
			request.Price,
			request.MinPrice,
			request.CreatedOn,
			request.UpdatedOn);

		var product = await _mediator.Send(command, cancellationToken);

		return Ok(_mapper.Map<ProductResponse>(product));
	}

	/// <summary>
	/// Receive a product deletion from Central system
	/// </summary>
	[HttpDelete("receive/{productId:guid}")]
	[ProducesResponseType(StatusCodes.Status204NoContent)]
	[ProducesResponseType(StatusCodes.Status404NotFound)]
	public async Task<IActionResult> DeleteFromCentral(Guid productId, CancellationToken cancellationToken)
	{
		_logger.LogInformation("Receiving delete request for product {ProductId} from Central", productId);

		var existingProduct = await _mediator.Send(new GetProductByIdQuery(productId), cancellationToken);
		if (existingProduct == null)
		{
			return NotFound();
		}

		await _mediator.Send(new DeleteProductCommand(productId), cancellationToken);

		return NoContent();
	}
}
