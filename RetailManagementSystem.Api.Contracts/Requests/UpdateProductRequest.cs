namespace RetailManagementSystem.Api.Contracts.Requests;

public record UpdateProductRequest(
	string? Name,
	string? Description,
	decimal? Price,
	decimal? MinPrice);
