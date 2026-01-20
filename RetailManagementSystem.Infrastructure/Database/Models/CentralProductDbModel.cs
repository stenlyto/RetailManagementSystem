namespace RetailManagementSystem.Infrastructure.Database.Models;

/// <summary>
/// Database entity for Product in Central database
/// </summary>
public class CentralProductDbModel
{
	public Guid Id { get; set; }

	public string Name { get; set; } = string.Empty;

	public string? Description { get; set; }

	public decimal Price { get; set; }

	public decimal MinPrice { get; set; }

	public DateTime CreatedOn { get; set; }

	public DateTime UpdatedOn { get; set; }

	/// <summary>
	/// Navigation property to the store associations (many-to-many)
	/// </summary>
	public ICollection<StoreProductDbModel> StoreProducts { get; set; } = new List<StoreProductDbModel>();
}
