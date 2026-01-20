namespace RetailManagementSystem.Domain.Entities;

/// <summary>
/// Domain model for Product in Store system
/// </summary>
public class Product
{
	public Guid Id { get; set; }

	public string Name { get; set; } = string.Empty;

	public string? Description { get; set; }

	public decimal Price { get; set; }

	public decimal MinPrice { get; set; }

	public DateTime CreatedOn { get; set; }

	public DateTime UpdatedOn { get; set; }

	public static Product Create(string name, string? description, decimal price, decimal minPrice)
	{
		var now = DateTime.UtcNow;
		return new Product
		{
			Id = Guid.NewGuid(),
			Name = name,
			Description = description,
			Price = price,
			MinPrice = minPrice,
			CreatedOn = now,
			UpdatedOn = now
		};
	}

	public void Update(string? name, string? description, decimal? price, decimal? minPrice)
	{
		Name = name ?? Name;
		Description = description ?? Description;
		Price = price ?? Price;
		MinPrice = minPrice ?? MinPrice;
		UpdatedOn = DateTime.UtcNow;
	}
}
