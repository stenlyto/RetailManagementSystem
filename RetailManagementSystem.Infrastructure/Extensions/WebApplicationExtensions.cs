using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using RetailManagementSystem.Domain.Entities;
using RetailManagementSystem.Domain.Repositories;
using RetailManagementSystem.Infrastructure.Database;

namespace RetailManagementSystem.Infrastructure.Extensions;

public static class WebApplicationExtensions
{
	/// <summary>
	/// Apply migrations for Store database
	/// </summary>
	public static async Task ApplyStoreMigrationsAsync(this IHost app)
	{
		using var scope = app.Services.CreateScope();
		var dbContext = scope.ServiceProvider.GetRequiredService<StoreDbContext>();
		var logger = scope.ServiceProvider.GetRequiredService<ILogger<StoreDbContext>>();

		try
		{
			logger.LogInformation("Applying Store database migrations...");
			await dbContext.Database.MigrateAsync();
			logger.LogInformation("Store database migrations applied successfully.");
		}
		catch (Exception ex)
		{
			logger.LogError(ex, "An error occurred while migrating the Store database.");
			throw;
		}
	}

	/// <summary>
	/// Apply migrations and seed data for Central database
	/// </summary>
	public static async Task ApplyCentralMigrationsAndSeedAsync(this IHost app)
	{
		using var scope = app.Services.CreateScope();
		var dbContext = scope.ServiceProvider.GetRequiredService<CentralDbContext>();
		var storeRepository = scope.ServiceProvider.GetRequiredService<IStoreRepository>();
		var logger = scope.ServiceProvider.GetRequiredService<ILogger<CentralDbContext>>();

		try
		{
			logger.LogInformation("Applying Central database migrations...");
			await dbContext.Database.MigrateAsync();
			logger.LogInformation("Central database migrations applied successfully.");

			// Seed demo stores if they don't exist
			await SeedDemoStoresAsync(storeRepository, logger);
		}
		catch (Exception ex)
		{
			logger.LogError(ex, "An error occurred while migrating or seeding the Central database.");
			throw;
		}
	}

	private static async Task SeedDemoStoresAsync(IStoreRepository storeRepository, ILogger logger)
	{
		if (await storeRepository.AnyAsync())
		{
			logger.LogInformation("Stores already exist, skipping seed.");
			return;
		}

		var stores = new[]
		{
			Store.Create("BILLA-LYULIN", "Billa Lyulin", "https://localhost:7100"),
			Store.Create("BILLA-DIANABAD", "Billa Dianabad", "https://localhost:7101")
		};

		await storeRepository.AddRangeAsync(stores);
		logger.LogInformation("Seeded demo stores: {Stores}", string.Join(", ", stores.Select(s => s.Name)));
	}
}
