namespace RetailManagementSystem.Domain.Entities;

/// <summary>
/// Domain model for the association between Stores and Products
/// </summary>
public class StoreProduct
{
	public Guid StoreId { get; set; }

	public Guid ProductId { get; set; }

	/// <summary>
	/// Store information (loaded separately, not via EF navigation)
	/// </summary>
	public Store? Store { get; set; }

	/// <summary>
	/// Indicates if this association was created from Central (true) or synced from Store (false)
	/// </summary>
	public bool CreatedFromCentral { get; set; }

	/// <summary>
	/// When this product-store association was created
	/// </summary>
	public DateTime CreatedOn { get; set; }

	public static StoreProduct Create(Guid storeId, Guid productId, bool createdFromCentral)
	{
		return new StoreProduct
		{
			StoreId = storeId,
			ProductId = productId,
			CreatedFromCentral = createdFromCentral,
			CreatedOn = DateTime.UtcNow
		};
	}
}
