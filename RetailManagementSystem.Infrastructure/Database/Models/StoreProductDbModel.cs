namespace RetailManagementSystem.Infrastructure.Database.Models;

/// <summary>
/// Junction entity for many-to-many relationship between Stores and Products in database
/// </summary>
public class StoreProductDbModel
{
	public Guid StoreId { get; set; }

	public Guid ProductId { get; set; }

	/// <summary>
	/// Navigation property to the Store
	/// </summary>
	public StoreDbModel Store { get; set; } = null!;

	/// <summary>
	/// Navigation property to the Product
	/// </summary>
	public CentralProductDbModel Product { get; set; } = null!;

	/// <summary>
	/// Indicates if this association was created from Central (true) or synced from Store (false)
	/// </summary>
	public bool CreatedFromCentral { get; set; }

	/// <summary>
	/// When this product-store association was created
	/// </summary>
	public DateTime CreatedOn { get; set; }
}
