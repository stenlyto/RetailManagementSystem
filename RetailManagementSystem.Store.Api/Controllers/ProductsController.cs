using AutoMapper;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using RetailManagementSystem.Api.Contracts.Requests;
using RetailManagementSystem.Api.Contracts.Responses;
using RetailManagementSystem.Application.UseCases.Store.Commands;
using RetailManagementSystem.Application.UseCases.Store.Queries;

namespace RetailManagementSystem.Store.Api.Controllers;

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
	/// Get all products in this store
	/// </summary>
	[HttpGet]
	[ProducesResponseType(typeof(IEnumerable<ProductResponse>), StatusCodes.Status200OK)]
	public async Task<ActionResult<IEnumerable<ProductResponse>>> GetAll(CancellationToken cancellationToken)
	{
		var products = await _mediator.Send(new GetAllProductsQuery(), cancellationToken);
		var response = _mapper.Map<IEnumerable<ProductResponse>>(products);

		return Ok(response);
	}

	/// <summary>
	/// Get a specific product by ID
	/// </summary>
	[HttpGet("{id:guid}")]
	[ProducesResponseType(typeof(ProductResponse), StatusCodes.Status200OK)]
	[ProducesResponseType(StatusCodes.Status404NotFound)]
	public async Task<ActionResult<ProductResponse>> GetById(Guid id, CancellationToken cancellationToken)
	{
		var product = await _mediator.Send(new GetProductByIdQuery(id), cancellationToken);
		if (product == null)
		{
			return NotFound();
		}

		return Ok(_mapper.Map<ProductResponse>(product));
	}

	/// <summary>
	/// Create a new product (automatically syncs to Central)
	/// </summary>
	[HttpPost]
	[ProducesResponseType(typeof(ProductResponse), StatusCodes.Status201Created)]
	[ProducesResponseType(StatusCodes.Status400BadRequest)]
	public async Task<ActionResult<ProductResponse>> Create(
		[FromBody] CreateProductRequest request,
		CancellationToken cancellationToken)
	{
		if (string.IsNullOrWhiteSpace(request.Name))
		{
			return BadRequest("Product name is required");
		}

		var command = new CreateProductCommand(
			request.Name,
			request.Description,
			request.Price,
			request.MinPrice);

		var product = await _mediator.Send(command, cancellationToken);
		var response = _mapper.Map<ProductResponse>(product);

		return CreatedAtAction(nameof(GetById), new { id = product.Id }, response);
	}

	/// <summary>
	/// Update an existing product (automatically syncs to Central)
	/// </summary>
	[HttpPut("{id:guid}")]
	[ProducesResponseType(typeof(ProductResponse), StatusCodes.Status200OK)]
	[ProducesResponseType(StatusCodes.Status404NotFound)]
	[ProducesResponseType(StatusCodes.Status400BadRequest)]
	public async Task<ActionResult<ProductResponse>> Update(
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

		var command = new UpdateProductCommand(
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

		return Ok(_mapper.Map<ProductResponse>(product));
	}

	/// <summary>
	/// Delete a product (automatically syncs deletion to Central)
	/// </summary>
	[HttpDelete("{id:guid}")]
	[ProducesResponseType(StatusCodes.Status204NoContent)]
	[ProducesResponseType(StatusCodes.Status404NotFound)]
	public async Task<IActionResult> Delete(Guid id, CancellationToken cancellationToken)
	{
		var deleted = await _mediator.Send(new DeleteProductCommand(id), cancellationToken);
		if (!deleted)
		{
			return NotFound();
		}

		return NoContent();
	}
}
