namespace RetailManagementSystem.Infrastructure.Messaging.Events;

/// <summary>
/// Event published when a product is created or updated
/// </summary>
public record ProductSyncEvent
{
	public Guid ProductId { get; init; }
	public string Name { get; init; } = string.Empty;
	public string? Description { get; init; }
	public decimal Price { get; init; }
	public decimal MinPrice { get; init; }
	public DateTime CreatedOn { get; init; }
	public DateTime UpdatedOn { get; init; }

	/// <summary>
	/// The store code this event originated from (for Store→Central sync)
	/// </summary>
	public string? SourceStoreCode { get; init; }

	/// <summary>
	/// The store ID this event is targeted to (for Central→Store sync)
	/// </summary>
	public Guid? TargetStoreId { get; init; }

	/// <summary>
	/// The store code this event is targeted to (for Central→Store sync)
	/// </summary>
	public string? TargetStoreCode { get; init; }

	/// <summary>
	/// Indicates if this is a delete operation
	/// </summary>
	public bool IsDeleted { get; init; }

	/// <summary>
	/// Timestamp when the event was created
	/// </summary>
	public DateTime EventTimestamp { get; init; } = DateTime.UtcNow;
}
