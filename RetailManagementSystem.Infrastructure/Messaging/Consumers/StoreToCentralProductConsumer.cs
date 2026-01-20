using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using RetailManagementSystem.Domain.Entities;
using RetailManagementSystem.Domain.Services;
using RetailManagementSystem.Infrastructure.Messaging.Events;

namespace RetailManagementSystem.Infrastructure.Messaging.Consumers;

/// <summary>
/// Consumer for product sync events from Store to Central
/// Runs in the Central API
/// </summary>
public class StoreToCentralProductConsumer : KafkaConsumerBase<ProductSyncEvent>
{
	private readonly IServiceScopeFactory _scopeFactory;
	private readonly ILogger<StoreToCentralProductConsumer> _logger;

	public StoreToCentralProductConsumer(
		IConfiguration configuration,
		IServiceScopeFactory scopeFactory,
		ILogger<StoreToCentralProductConsumer> logger)
		: base(configuration, Topics.StoreToCentralProductSync, "central-product-sync-group", logger)
	{
		_scopeFactory = scopeFactory;
		_logger = logger;
	}

	protected override async Task ProcessMessageAsync(ProductSyncEvent message, CancellationToken cancellationToken)
	{
		_logger.LogInformation(
			"Processing product sync from store {StoreCode}: ProductId={ProductId}, IsDeleted={IsDeleted}",
			message.SourceStoreCode, message.ProductId, message.IsDeleted);

		using var scope = _scopeFactory.CreateScope();
		var productService = scope.ServiceProvider.GetRequiredService<ICentralProductService>();

		try
		{
			if (message.IsDeleted)
			{
				await productService.ReceiveDeleteFromStoreAsync(
					message.ProductId,
					message.SourceStoreCode!,
					cancellationToken);

				_logger.LogInformation(
					"Deleted product {ProductId} from Central (synced from store {StoreCode})",
					message.ProductId, message.SourceStoreCode);
			}
			else
			{
				var product = new CentralProduct
				{
					Id = message.ProductId,
					Name = message.Name,
					Description = message.Description,
					Price = message.Price,
					MinPrice = message.MinPrice,
					CreatedOn = message.CreatedOn,
					UpdatedOn = message.UpdatedOn
				};

				await productService.ReceiveProductFromStoreAsync(
					product,
					message.SourceStoreCode!,
					cancellationToken);

				_logger.LogInformation(
					"Synced product {ProductId} from store {StoreCode} to Central",
					message.ProductId, message.SourceStoreCode);
			}
		}
		catch (Exception ex)
		{
			_logger.LogError(ex,
				"Failed to process product sync from store {StoreCode}: ProductId={ProductId}",
				message.SourceStoreCode, message.ProductId);
			throw;
		}
	}
}
