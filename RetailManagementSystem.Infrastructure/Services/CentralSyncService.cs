using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using RetailManagementSystem.Domain.Entities;
using RetailManagementSystem.Domain.Services;
using RetailManagementSystem.Infrastructure.Messaging;
using RetailManagementSystem.Infrastructure.Messaging.Events;

namespace RetailManagementSystem.Infrastructure.Services;

/// <summary>
/// Service for syncing products from Store to Central using Kafka
/// </summary>
public class CentralSyncService : ICentralSyncService
{
	private readonly IMessagePublisher _messagePublisher;
	private readonly ILogger<CentralSyncService> _logger;
	private readonly string _storeCode;

	public CentralSyncService(
		IMessagePublisher messagePublisher,
		IConfiguration configuration,
		ILogger<CentralSyncService> logger)
	{
		_messagePublisher = messagePublisher;
		_logger = logger;
		_storeCode = configuration["Store:Code"] ?? throw new InvalidOperationException("Store:Code is not configured");
	}

	public async Task<bool> SyncProductToCentralAsync(Product product, CancellationToken cancellationToken = default)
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
				SourceStoreCode = _storeCode,
				IsDeleted = false,
				EventTimestamp = DateTime.UtcNow
			};

			await _messagePublisher.PublishAsync(
				Topics.StoreToCentralProductSync,
				syncEvent,
				product.Id.ToString(),
				cancellationToken);

			_logger.LogInformation(
				"Published product sync event to Central: ProductId={ProductId}, StoreCode={StoreCode}",
				product.Id, _storeCode);

			return true;
		}
		catch (Exception ex)
		{
			_logger.LogError(ex, "Failed to publish product sync event: ProductId={ProductId}", product.Id);
			return false;
		}
	}

	public async Task<bool> DeleteProductFromCentralAsync(Guid productId, CancellationToken cancellationToken = default)
	{
		try
		{
			var syncEvent = new ProductSyncEvent
			{
				ProductId = productId,
				SourceStoreCode = _storeCode,
				IsDeleted = true,
				EventTimestamp = DateTime.UtcNow
			};

			await _messagePublisher.PublishAsync(
				Topics.StoreToCentralProductSync,
				syncEvent,
				productId.ToString(),
				cancellationToken);

			_logger.LogInformation(
				"Published product delete event to Central: ProductId={ProductId}, StoreCode={StoreCode}",
				productId, _storeCode);

			return true;
		}
		catch (Exception ex)
		{
			_logger.LogError(ex, "Failed to publish product delete event: ProductId={ProductId}", productId);
			return false;
		}
	}
}
