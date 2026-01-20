using AutoMapper;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using RetailManagementSystem.Api.Contracts.Requests;
using RetailManagementSystem.Api.Contracts.Responses;
using RetailManagementSystem.Application.UseCases.Central.Stores.Commands;
using RetailManagementSystem.Application.UseCases.Central.Stores.Queries;

namespace RetailManagementSystem.Central.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class StoresController : ControllerBase
{
	private readonly IMediator _mediator;
	private readonly IMapper _mapper;

	public StoresController(IMediator mediator, IMapper mapper)
	{
		_mediator = mediator;
		_mapper = mapper;
	}

	/// <summary>
	/// Get all registered stores
	/// </summary>
	[HttpGet]
	[ProducesResponseType(typeof(IEnumerable<StoreResponse>), StatusCodes.Status200OK)]
	public async Task<ActionResult<IEnumerable<StoreResponse>>> GetAll(CancellationToken cancellationToken)
	{
		var stores = await _mediator.Send(new GetAllStoresQuery(), cancellationToken);
		var response = _mapper.Map<IEnumerable<StoreResponse>>(stores);

		return Ok(response);
	}

	/// <summary>
	/// Get a specific store by ID
	/// </summary>
	[HttpGet("{id:guid}")]
	[ProducesResponseType(typeof(StoreResponse), StatusCodes.Status200OK)]
	[ProducesResponseType(StatusCodes.Status404NotFound)]
	public async Task<ActionResult<StoreResponse>> GetById(Guid id, CancellationToken cancellationToken)
	{
		var store = await _mediator.Send(new GetStoreByIdQuery(id), cancellationToken);
		if (store == null)
		{
			return NotFound();
		}

		return Ok(_mapper.Map<StoreResponse>(store));
	}

	/// <summary>
	/// Register a new store
	/// </summary>
	[HttpPost]
	[ProducesResponseType(typeof(StoreResponse), StatusCodes.Status201Created)]
	[ProducesResponseType(StatusCodes.Status400BadRequest)]
	public async Task<ActionResult<StoreResponse>> Create(
		[FromBody] CreateStoreRequest request,
		CancellationToken cancellationToken)
	{
		if (string.IsNullOrWhiteSpace(request.Code) || string.IsNullOrWhiteSpace(request.Name))
		{
			return BadRequest("Store code and name are required");
		}

		var command = new CreateStoreCommand(request.Code, request.Name, request.ApiUrl);
		var store = await _mediator.Send(command, cancellationToken);
		var response = _mapper.Map<StoreResponse>(store);

		return CreatedAtAction(nameof(GetById), new { id = store.Id }, response);
	}

	/// <summary>
	/// Delete a store
	/// </summary>
	[HttpDelete("{id:guid}")]
	[ProducesResponseType(StatusCodes.Status204NoContent)]
	[ProducesResponseType(StatusCodes.Status404NotFound)]
	public async Task<IActionResult> Delete(Guid id, CancellationToken cancellationToken)
	{
		var deleted = await _mediator.Send(new DeleteStoreCommand(id), cancellationToken);
		if (!deleted)
		{
			return NotFound();
		}

		return NoContent();
	}
}
