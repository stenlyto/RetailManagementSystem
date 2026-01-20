namespace RetailManagementSystem.Api.Contracts.Requests;

/// <summary>
/// Request sent from Central to Store when pushing a product
/// </summary>
public record PushProductToStoreRequest(
	Guid ProductId,
	string? Name = null,
	string? Description = null,
	decimal? Price = null,
	decimal? MinPrice = null,
	DateTime? CreatedOn = null,
	DateTime? UpdatedOn = null);
