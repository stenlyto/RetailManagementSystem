namespace RetailManagementSystem.Api.Contracts.Requests;

/// <summary>
/// Request to create a product in Central and sync to specific stores
/// </summary>
public record CentralCreateProductRequest(
    string Name,
    string? Description,
    decimal Price,
    decimal MinPrice,
    IEnumerable<Guid> TargetStoreIds);
