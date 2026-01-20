namespace RetailManagementSystem.Api.Contracts.Requests;

public record CreateProductRequest(
    string Name,
    string? Description,
    decimal Price,
    decimal MinPrice);
