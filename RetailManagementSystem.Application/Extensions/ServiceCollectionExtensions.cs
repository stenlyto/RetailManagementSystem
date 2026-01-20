using Microsoft.Extensions.DependencyInjection;
using RetailManagementSystem.Application.UseCases.Central.Products.Commands;
using RetailManagementSystem.Application.UseCases.Store.Commands;

namespace RetailManagementSystem.Application.Extensions;

public static class ServiceCollectionExtensions
{
	/// <summary>
	/// Configure Application services for Store API
	/// Registers only Product-related handlers (from UseCases.Store namespace)
	/// </summary>
	public static IServiceCollection ConfigureStoreApplication(this IServiceCollection services)
	{
		// MediatR - only register handlers from UseCases.Store namespace
		services.AddMediatR(config =>
		{
			config.RegisterServicesFromAssemblyContaining<CreateProductCommand>();

			// Only include UseCases.Store namespace
			config.TypeEvaluator = type =>
				type.Namespace != null &&
				type.Namespace.Contains("UseCases.Store");

			config.AutoRegisterRequestProcessors = true;
		});

		// AutoMapper
		services.AddAutoMapper(typeof(ServiceCollectionExtensions).Assembly);

		return services;
	}

	/// <summary>
	/// Configure Application services for Central API
	/// Registers only Central handlers (Products and Stores from UseCases.Central namespace)
	/// </summary>
	public static IServiceCollection ConfigureCentralApplication(this IServiceCollection services)
	{
		// MediatR - only register handlers from UseCases.Central namespace
		services.AddMediatR(config =>
		{
			config.RegisterServicesFromAssemblyContaining<CreateCentralProductCommand>();

			// Only include UseCases.Central namespace
			config.TypeEvaluator = type =>
				type.Namespace != null &&
				type.Namespace.Contains("UseCases.Central");

			config.AutoRegisterRequestProcessors = true;
		});

		// AutoMapper
		services.AddAutoMapper(typeof(ServiceCollectionExtensions).Assembly);

		return services;
	}
}
