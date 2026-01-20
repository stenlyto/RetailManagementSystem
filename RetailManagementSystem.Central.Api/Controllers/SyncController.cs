using AutoMapper;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using RetailManagementSystem.Api.Contracts.Requests;
using RetailManagementSystem.Api.Contracts.Responses;
using RetailManagementSystem.Application.UseCases.Central.Products.Commands;

namespace RetailManagementSystem.Central.Api.Controllers;

/// <summary>
/// Endpoint for receiving product syncs from Store applications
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
	/// Receive a product sync from a store
	/// </summary>
	[HttpPost("receive")]
	[ProducesResponseType(typeof(CentralProductResponse), StatusCodes.Status200OK)]
	[ProducesResponseType(StatusCodes.Status400BadRequest)]
	public async Task<ActionResult<CentralProductResponse>> ReceiveFromStore(
		[FromBody] SyncProductRequest request,
		CancellationToken cancellationToken)
	{
		_logger.LogInformation("Receiving product {ProductId} from store {StoreCode}",
			request.ProductId, request.StoreCode);

		try
		{
			var command = new ReceiveProductFromStoreCommand(
				request.ProductId,
				request.StoreCode,
				request.Name,
				request.Description,
				request.Price,
				request.MinPrice,
				request.CreatedOn,
				request.UpdatedOn);

			var product = await _mediator.Send(command, cancellationToken);

			return Ok(_mapper.Map<CentralProductResponse>(product));
		}
		catch (InvalidOperationException ex)
		{
			_logger.LogWarning(ex, "Failed to receive product from store {StoreCode}", request.StoreCode);

			return BadRequest(ex.Message);
		}
	}

	/// <summary>
	/// Receive a product deletion from a store
	/// </summary>
	[HttpDelete("receive/{productId:guid}")]
	[ProducesResponseType(StatusCodes.Status204NoContent)]
	[ProducesResponseType(StatusCodes.Status400BadRequest)]
	public async Task<IActionResult> DeleteFromStore(
		Guid productId,
		[FromQuery] string storeCode,
		CancellationToken cancellationToken)
	{
		_logger.LogInformation("Receiving delete request for product {ProductId} from store {StoreCode}",
			productId, storeCode);

		if (string.IsNullOrWhiteSpace(storeCode))
		{
			return BadRequest("Store code is required");
		}

		await _mediator.Send(new ReceiveDeleteFromStoreCommand(productId, storeCode), cancellationToken);

		return NoContent();
	}
}
