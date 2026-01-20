namespace RetailManagementSystem.Api.Contracts.Responses;

public record CentralProductResponse(
    Guid Id,
    string Name,
    string? Description,
    decimal Price,
    decimal MinPrice,
    DateTime CreatedOn,
    DateTime UpdatedOn,
    IEnumerable<ProductStoreAssociationResponse> Stores);

/// <summary>
/// Represents a store association for a product
/// </summary>
public record ProductStoreAssociationResponse(
    Guid StoreId,
    string StoreCode,
    string StoreName,
    bool CreatedFromCentral,
    DateTime AssociatedOn);
