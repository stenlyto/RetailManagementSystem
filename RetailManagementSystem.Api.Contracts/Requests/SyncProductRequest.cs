namespace RetailManagementSystem.Api.Contracts.Requests;

/// <summary>
/// Request sent from Store to Central when syncing a product
/// </summary>
public record SyncProductRequest(
	Guid ProductId,
	string? Name,
	string? Description,
	decimal? Price,
	decimal? MinPrice,
	DateTime? CreatedOn,
	DateTime? UpdatedOn,
	string StoreCode);
