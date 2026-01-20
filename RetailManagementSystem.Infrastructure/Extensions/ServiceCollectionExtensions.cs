using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using RetailManagementSystem.Domain.Repositories;
using RetailManagementSystem.Domain.Services;
using RetailManagementSystem.Infrastructure.Database;
using RetailManagementSystem.Infrastructure.Messaging;
using RetailManagementSystem.Infrastructure.Messaging.Consumers;
using RetailManagementSystem.Infrastructure.Repositories;
using RetailManagementSystem.Infrastructure.Services;

namespace RetailManagementSystem.Infrastructure.Extensions;

public static class ServiceCollectionExtensions
{
	/// <summary>
	/// Configure Infrastructure services for Store API
	/// </summary>
	public static IServiceCollection ConfigureStoreInfrastructure(this IServiceCollection services)
	{
		// AutoMapper
		services.AddAutoMapper(typeof(ServiceCollectionExtensions).Assembly);

		// Database - Store only
		services
			.AddEntityFrameworkSqlServer()
			.AddDbContextPool<StoreDbContext>((serviceProvider, options) =>
			{
				var configuration = serviceProvider.GetRequiredService<IConfiguration>();
				var connectionString = configuration.GetConnectionString("StoreDatabase");
				options.UseSqlServer(connectionString)
					.EnableDetailedErrors();
				options.UseInternalServiceProvider(serviceProvider);
			});

		// Repositories - Store only
		services.AddScoped<IProductRepository, ProductRepository>();

		// Kafka
		services.AddSingleton<IMessagePublisher, KafkaMessagePublisher>();
		services.AddHostedService<CentralToStoreProductConsumer>();

		// Domain Services - Store only
		services.AddScoped<IProductService, ProductService>();
		services.AddScoped<ICentralSyncService, CentralSyncService>();

		return services;
	}

	/// <summary>
	/// Configure Infrastructure services for Central API
	/// </summary>
	public static IServiceCollection ConfigureCentralInfrastructure(this IServiceCollection services)
	{
		// AutoMapper
		services.AddAutoMapper(typeof(ServiceCollectionExtensions).Assembly);

		// Database - Central only
		services
			.AddEntityFrameworkSqlServer()
			.AddDbContextPool<CentralDbContext>((serviceProvider, options) =>
			{
				var configuration = serviceProvider.GetRequiredService<IConfiguration>();
				var connectionString = configuration.GetConnectionString("CentralDatabase");
				options.UseSqlServer(connectionString)
					.EnableDetailedErrors();
				options.UseInternalServiceProvider(serviceProvider);
			});

		// Repositories - Central only
		services.AddScoped<IStoreRepository, StoreRepository>();
		services.AddScoped<ICentralProductRepository, CentralProductRepository>();

		// Kafka
		services.AddSingleton<IMessagePublisher, KafkaMessagePublisher>();
		services.AddHostedService<StoreToCentralProductConsumer>();

		// Domain Services - Central only
		services.AddScoped<IStoreService, StoreService>();
		services.AddScoped<IStoreSyncService, StoreSyncService>();
		services.AddScoped<ICentralProductService, CentralProductService>();

		return services;
	}
}
