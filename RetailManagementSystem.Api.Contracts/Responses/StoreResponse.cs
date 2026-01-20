namespace RetailManagementSystem.Api.Contracts.Responses;

public record StoreResponse(
    Guid Id,
    string Code,
    string Name,
    string ApiUrl,
    bool IsActive);
