namespace RetailManagementSystem.Infrastructure.Database.Models;

/// <summary>
/// Database entity for Product in Store database
/// </summary>
public class ProductDbModel
{
	public Guid Id { get; set; }

	public string Name { get; set; } = string.Empty;

	public string? Description { get; set; }

	public decimal Price { get; set; }

	public decimal MinPrice { get; set; }

	public DateTime CreatedOn { get; set; }

	public DateTime UpdatedOn { get; set; }
}
