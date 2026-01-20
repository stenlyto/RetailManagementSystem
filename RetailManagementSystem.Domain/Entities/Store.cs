namespace RetailManagementSystem.Domain.Entities;

/// <summary>
/// Domain model for Store in the retail chain
/// </summary>
public class Store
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

	public static Store Create(string code, string name, string apiUrl)
	{
		return new Store
		{
			Id = Guid.NewGuid(),
			Code = code,
			Name = name,
			ApiUrl = apiUrl,
			CreatedOn = DateTime.UtcNow,
			IsActive = true
		};
	}
}
