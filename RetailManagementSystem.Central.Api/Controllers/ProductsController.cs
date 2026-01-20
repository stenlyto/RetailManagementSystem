using AutoMapper;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using RetailManagementSystem.Api.Contracts.Requests;
using RetailManagementSystem.Api.Contracts.Responses;
using RetailManagementSystem.Application.UseCases.Central.Products.Commands;
using RetailManagementSystem.Application.UseCases.Central.Products.Queries;

namespace RetailManagementSystem.Central.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ProductsController : ControllerBase
{
	private readonly IMediator _mediator;
	private readonly IMapper _mapper;

	public ProductsController(IMediator mediator, IMapper mapper)
	{
		_mediator = mediator;
		_mapper = mapper;
	}

	/// <summary>
	/// Get all products across all stores
	/// </summary>
	[HttpGet]
	[ProducesResponseType(typeof(IEnumerable<CentralProductResponse>), StatusCodes.Status200OK)]
	public async Task<ActionResult<IEnumerable<CentralProductResponse>>> GetAll(CancellationToken cancellationToken)
	{
		var products = await _mediator.Send(new GetAllCentralProductsQuery(), cancellationToken);
		var response = _mapper.Map<IEnumerable<CentralProductResponse>>(products);

		return Ok(response);
	}

	/// <summary>
	/// Get all products for a specific store
	/// </summary>
	[HttpGet("by-store/{storeId:guid}")]
	[ProducesResponseType(typeof(IEnumerable<CentralProductResponse>), StatusCodes.Status200OK)]
	public async Task<ActionResult<IEnumerable<CentralProductResponse>>> GetByStore(
		Guid storeId,
		CancellationToken cancellationToken)
	{
		var products = await _mediator.Send(new GetProductsByStoreQuery(storeId), cancellationToken);
		var response = _mapper.Map<IEnumerable<CentralProductResponse>>(products);

		return Ok(response);
	}

	/// <summary>
	/// Get a specific product by ID
	/// </summary>
	[HttpGet("{id:guid}")]
	[ProducesResponseType(typeof(CentralProductResponse), StatusCodes.Status200OK)]
	[ProducesResponseType(StatusCodes.Status404NotFound)]
	public async Task<ActionResult<CentralProductResponse>> GetById(Guid id, CancellationToken cancellationToken)
	{
		var product = await _mediator.Send(new GetCentralProductByIdQuery(id), cancellationToken);
		if (product == null)
		{
			return NotFound();
		}

		return Ok(_mapper.Map<CentralProductResponse>(product));
	}

	/// <summary>
	/// Create a new product for specific stores (automatically syncs to those stores)
	/// </summary>
	[HttpPost]
	[ProducesResponseType(typeof(CentralProductResponse), StatusCodes.Status201Created)]
	[ProducesResponseType(StatusCodes.Status400BadRequest)]
	public async Task<ActionResult<CentralProductResponse>> Create(
		[FromBody] CentralCreateProductRequest request,
		CancellationToken cancellationToken)
	{
		if (string.IsNullOrWhiteSpace(request.Name))
		{
			return BadRequest("Product name is required");
		}

		if (request.TargetStoreIds == null || !request.TargetStoreIds.Any())
		{
			return BadRequest("At least one target store ID is required");
		}

		try
		{
			var command = new CreateCentralProductCommand(
				request.Name,
				request.Description,
				request.Price,
				request.MinPrice,
				request.TargetStoreIds);

			var product = await _mediator.Send(command, cancellationToken);
			var response = _mapper.Map<CentralProductResponse>(product);

			return CreatedAtAction(nameof(GetById), new { id = product.Id }, response);
		}
		catch (InvalidOperationException ex)
		{
			return BadRequest(ex.Message);
		}
	}

	/// <summary>
	/// Update an existing product (automatically syncs to all associated stores)
	/// </summary>
	[HttpPut("{id:guid}")]
	[ProducesResponseType(typeof(CentralProductResponse), StatusCodes.Status200OK)]
	[ProducesResponseType(StatusCodes.Status404NotFound)]
	[ProducesResponseType(StatusCodes.Status400BadRequest)]
	public async Task<ActionResult<CentralProductResponse>> Update(
		Guid id,
		[FromBody] UpdateProductRequest request,
		CancellationToken cancellationToken)
	{

		if (string.IsNullOrWhiteSpace(request.Name) &&
			string.IsNullOrWhiteSpace(request.Description) &&
			request.Price is null &&
			request.MinPrice is null)
		{
			return BadRequest("At least one product field must be provided");
		}

		var command = new UpdateCentralProductCommand(
			id,
			request.Name,
			request.Description,
			request.Price,
			request.MinPrice);

		var product = await _mediator.Send(command, cancellationToken);

		if (product == null)
		{
			return NotFound();
		}

		return Ok(_mapper.Map<CentralProductResponse>(product));
	}

	/// <summary>
	/// Delete a product (automatically syncs deletion to all associated stores)
	/// </summary>
	[HttpDelete("{id:guid}")]
	[ProducesResponseType(StatusCodes.Status204NoContent)]
	[ProducesResponseType(StatusCodes.Status404NotFound)]
	public async Task<IActionResult> Delete(Guid id, CancellationToken cancellationToken)
	{
		var deleted = await _mediator.Send(new DeleteCentralProductCommand(id), cancellationToken);
		if (!deleted)
		{
			return NotFound();
		}

		return NoContent();
	}

	/// <summary>
	/// Add a product to a store (creates the association and syncs to that store)
	/// </summary>
	[HttpPost("{productId:guid}/stores/{storeId:guid}")]
	[ProducesResponseType(typeof(CentralProductResponse), StatusCodes.Status200OK)]
	[ProducesResponseType(StatusCodes.Status404NotFound)]
	[ProducesResponseType(StatusCodes.Status400BadRequest)]
	public async Task<ActionResult<CentralProductResponse>> AddToStore(
		Guid productId,
		Guid storeId,
		CancellationToken cancellationToken)
	{
		try
		{
			var product = await _mediator.Send(new AddProductToStoreCommand(productId, storeId), cancellationToken);
			if (product == null)
			{
				return NotFound("Product not found");
			}

			return Ok(_mapper.Map<CentralProductResponse>(product));
		}
		catch (InvalidOperationException ex)
		{
			return BadRequest(ex.Message);
		}
	}

	/// <summary>
	/// Remove a product from a store (removes the association and syncs deletion to that store)
	/// </summary>
	[HttpDelete("{productId:guid}/stores/{storeId:guid}")]
	[ProducesResponseType(StatusCodes.Status204NoContent)]
	[ProducesResponseType(StatusCodes.Status404NotFound)]
	public async Task<IActionResult> RemoveFromStore(
		Guid productId,
		Guid storeId,
		CancellationToken cancellationToken)
	{
		var removed = await _mediator.Send(new RemoveProductFromStoreCommand(productId, storeId), cancellationToken);
		if (!removed)
		{
			return NotFound();
		}

		return NoContent();
	}
}
