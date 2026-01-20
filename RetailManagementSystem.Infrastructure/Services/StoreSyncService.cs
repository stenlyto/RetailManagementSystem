using Microsoft.Extensions.Logging;
using RetailManagementSystem.Domain.Entities;
using RetailManagementSystem.Domain.Services;
using RetailManagementSystem.Infrastructure.Messaging;
using RetailManagementSystem.Infrastructure.Messaging.Events;

namespace RetailManagementSystem.Infrastructure.Services;

/// <summary>
/// Service for syncing products from Central to Store using Kafka
/// </summary>
public class StoreSyncService : IStoreSyncService
{
	private readonly IMessagePublisher _messagePublisher;
	private readonly ILogger<StoreSyncService> _logger;

	public StoreSyncService(
		IMessagePublisher messagePublisher,
		ILogger<StoreSyncService> logger)
	{
		_messagePublisher = messagePublisher;
		_logger = logger;
	}

	public async Task<bool> PushProductToStoreAsync(CentralProduct product, Store store, CancellationToken cancellationToken = default)
	{
		try
		{
			var syncEvent = new ProductSyncEvent
			{
				ProductId = product.Id,
				Name = product.Name,
				Description = product.Description,
				Price = product.Price,
				MinPrice = product.MinPrice,
				CreatedOn = product.CreatedOn,
				UpdatedOn = product.UpdatedOn,
				TargetStoreId = store.Id,
				TargetStoreCode = store.Code,
				IsDeleted = false,
				EventTimestamp = DateTime.UtcNow
			};

			await _messagePublisher.PublishAsync(
				Topics.CentralToStoreProductSync,
				syncEvent,
				product.Id.ToString(),
				cancellationToken);

			_logger.LogInformation(
				"Published product sync event to store: ProductId={ProductId}, StoreCode={StoreCode}",
				product.Id, store.Code);

			return true;
		}
		catch (Exception ex)
		{
			_logger.LogError(ex,
				"Failed to publish product sync event to store: ProductId={ProductId}, StoreCode={StoreCode}",
				product.Id, store.Code);
			return false;
		}
	}

	public async Task<bool> DeleteProductFromStoreAsync(Guid productId, Store store, CancellationToken cancellationToken = default)
	{
		try
		{
			var syncEvent = new ProductSyncEvent
			{
				ProductId = productId,
				TargetStoreId = store.Id,
				TargetStoreCode = store.Code,
				IsDeleted = true,
				EventTimestamp = DateTime.UtcNow
			};

			await _messagePublisher.PublishAsync(
				Topics.CentralToStoreProductSync,
				syncEvent,
				productId.ToString(),
				cancellationToken);

			_logger.LogInformation(
				"Published product delete event to store: ProductId={ProductId}, StoreCode={StoreCode}",
				productId, store.Code);

			return true;
		}
		catch (Exception ex)
		{
			_logger.LogError(ex,
				"Failed to publish product delete event to store: ProductId={ProductId}, StoreCode={StoreCode}",
				productId, store.Code);
			return false;
		}
	}
}
