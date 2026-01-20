using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using RetailManagementSystem.Domain.Entities;
using RetailManagementSystem.Domain.Services;
using RetailManagementSystem.Infrastructure.Messaging.Events;

namespace RetailManagementSystem.Infrastructure.Messaging.Consumers;

/// <summary>
/// Consumer for product sync events from Central to Store
/// Runs in the Store API - only processes messages for this specific store
/// </summary>
public class CentralToStoreProductConsumer : KafkaConsumerBase<ProductSyncEvent>
{
	private readonly IServiceScopeFactory _scopeFactory;
	private readonly ILogger<CentralToStoreProductConsumer> _logger;
	private readonly string _storeCode;

	public CentralToStoreProductConsumer(
		IConfiguration configuration,
		IServiceScopeFactory scopeFactory,
		ILogger<CentralToStoreProductConsumer> logger)
		: base(configuration, Topics.CentralToStoreProductSync, GetGroupId(configuration), logger)
	{
		_scopeFactory = scopeFactory;
		_logger = logger;
		_storeCode = configuration["Store:Code"] ?? throw new InvalidOperationException("Store:Code is not configured");
	}

	private static string GetGroupId(IConfiguration configuration)
	{
		var storeCode = configuration["Store:Code"] ?? "unknown-store";
		return $"store-{storeCode}-product-sync-group";
	}

	protected override async Task ProcessMessageAsync(ProductSyncEvent message, CancellationToken cancellationToken)
	{
		// Only process messages targeted to this specific store
		if (!string.Equals(message.TargetStoreCode, _storeCode, StringComparison.OrdinalIgnoreCase))
		{
			_logger.LogDebug(
				"Ignoring message for store {TargetStore}, this is store {ThisStore}",
				message.TargetStoreCode, _storeCode);
			return;
		}

		_logger.LogInformation(
			"Processing product sync from Central: ProductId={ProductId}, IsDeleted={IsDeleted}",
			message.ProductId, message.IsDeleted);

		using var scope = _scopeFactory.CreateScope();
		var productService = scope.ServiceProvider.GetRequiredService<IProductService>();

		try
		{
			if (message.IsDeleted)
			{
				var deleted = await productService.DeleteProductAsync(message.ProductId, cancellationToken);

				if (deleted)
				{
					_logger.LogInformation(
						"Deleted product {ProductId} from store {StoreCode} (pushed from Central)",
						message.ProductId, _storeCode);
				}
				else
				{
					_logger.LogInformation(
						"Product {ProductId} not found in store {StoreCode} (already deleted)",
						message.ProductId, _storeCode);
				}
			}
			else
			{
				var product = new Product
				{
					Id = message.ProductId,
					Name = message.Name,
					Description = message.Description,
					Price = message.Price,
					MinPrice = message.MinPrice,
					CreatedOn = message.CreatedOn,
					UpdatedOn = message.UpdatedOn
				};

				await productService.UpsertFromCentralAsync(product, cancellationToken);

				_logger.LogInformation(
					"Synced product {ProductId} from Central to store {StoreCode}",
					message.ProductId, _storeCode);
			}
		}
		catch (Exception ex)
		{
			_logger.LogError(ex,
				"Failed to process product sync from Central: ProductId={ProductId}",
				message.ProductId);
			throw;
		}
	}
}
