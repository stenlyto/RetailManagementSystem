namespace RetailManagementSystem.Infrastructure.Database.Models;

/// <summary>
/// Database entity for Store in Central database
/// </summary>
public class StoreDbModel
{
	public Guid Id { get; set; }

	/// <summary>
	/// Store code/identifier (e.g., "BILLA-LYULIN", "BILLA-DIANABAD")
	/// </summary>
	public string Code { get; set; } = string.Empty;

	/// <summary>
	/// Display name of the store (e.g., "Billa Lyulin")
	/// </summary>
	public string Name { get; set; } = string.Empty;

	/// <summary>
	/// API endpoint URL for this store's API
	/// </summary>
	public string ApiUrl { get; set; } = string.Empty;

	public DateTime CreatedOn { get; set; }

	public bool IsActive { get; set; } = true;

	/// <summary>
	/// Navigation property to the product associations (many-to-many)
	/// </summary>
	public ICollection<StoreProductDbModel> StoreProducts { get; set; } = new List<StoreProductDbModel>();
}
