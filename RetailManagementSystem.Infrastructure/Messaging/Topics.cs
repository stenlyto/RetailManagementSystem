namespace RetailManagementSystem.Infrastructure.Messaging;

/// <summary>
/// Kafka topic names used in the system
/// </summary>
public static class Topics
{
	/// <summary>
	/// Topic for product sync events from Store to Central
	/// </summary>
	public const string StoreToCentralProductSync = "store-to-central-product-sync";

	/// <summary>
	/// Topic for product sync events from Central to Store
	/// </summary>
	public const string CentralToStoreProductSync = "central-to-store-product-sync";
}
