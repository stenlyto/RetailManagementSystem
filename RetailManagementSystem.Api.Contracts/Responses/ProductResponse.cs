namespace RetailManagementSystem.Api.Contracts.Responses;

public record ProductResponse(
    Guid Id,
    string Name,
    string? Description,
    decimal Price,
    decimal MinPrice,
    DateTime CreatedOn,
    DateTime UpdatedOn);
