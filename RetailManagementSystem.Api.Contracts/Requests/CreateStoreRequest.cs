namespace RetailManagementSystem.Api.Contracts.Requests;

public record CreateStoreRequest(
    string Code,
    string Name,
    string ApiUrl);
