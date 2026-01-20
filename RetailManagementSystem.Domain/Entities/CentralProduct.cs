namespace RetailManagementSystem.Domain.Entities;

/// <summary>
/// Domain model for Product in the Central system that supports many-to-many relationship with stores
/// </summary>
public class CentralProduct
{
	public Guid Id { get; set; }

	public string Name { get; set; } = string.Empty;

	public string? Description { get; set; }

	public decimal Price { get; set; }

	public decimal MinPrice { get; set; }

	public DateTime CreatedOn { get; set; }

	public DateTime UpdatedOn { get; set; }

	/// <summary>
	/// Store associations for this product (loaded separately, not EF navigation)
	/// </summary>
	public ICollection<StoreProduct> StoreProducts { get; set; } = new List<StoreProduct>();

	public static CentralProduct Create(string name, string? description, decimal price, decimal minPrice)
	{
		var now = DateTime.UtcNow;
		return new CentralProduct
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

	/// <summary>
	/// Add this product to a store (in-memory only, must be persisted separately)
	/// </summary>
	public void AddToStore(Guid storeId, bool createdFromCentral)
	{
		if (!StoreProducts.Any(sp => sp.StoreId == storeId))
		{
			StoreProducts.Add(StoreProduct.Create(storeId, Id, createdFromCentral));
		}
	}

	/// <summary>
	/// Remove this product from a store (in-memory only, must be persisted separately)
	/// </summary>
	public bool RemoveFromStore(Guid storeId)
	{
		var storeProduct = StoreProducts.FirstOrDefault(sp => sp.StoreId == storeId);
		if (storeProduct != null)
		{
			StoreProducts.Remove(storeProduct);
			return true;
		}
		return false;
	}

	/// <summary>
	/// Check if this product is associated with a store
	/// </summary>
	public bool IsInStore(Guid storeId)
	{
		return StoreProducts.Any(sp => sp.StoreId == storeId);
	}
}
