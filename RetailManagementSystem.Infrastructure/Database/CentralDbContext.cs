using Microsoft.EntityFrameworkCore;
using RetailManagementSystem.Infrastructure.Database.Models;

namespace RetailManagementSystem.Infrastructure.Database;

public class CentralDbContext : DbContext
{
	public CentralDbContext(DbContextOptions<CentralDbContext> options) : base(options)
	{
	}

	public DbSet<CentralProductDbModel> Products => Set<CentralProductDbModel>();
	public DbSet<StoreDbModel> Stores => Set<StoreDbModel>();
	public DbSet<StoreProductDbModel> StoreProducts => Set<StoreProductDbModel>();

	protected override void OnModelCreating(ModelBuilder modelBuilder)
	{
		// Store configuration
		modelBuilder.Entity<StoreDbModel>(entity =>
		{
			entity.ToTable("Stores");
			entity.HasKey(e => e.Id);

			entity.Property(e => e.Code)
				.IsRequired()
				.HasMaxLength(50);

			entity.Property(e => e.Name)
				.IsRequired()
				.HasMaxLength(100);

			entity.Property(e => e.ApiUrl)
				.IsRequired()
				.HasMaxLength(500);

			entity.HasIndex(e => e.Code).IsUnique();
		});

		// CentralProduct configuration
		modelBuilder.Entity<CentralProductDbModel>(entity =>
		{
			entity.ToTable("Products");
			entity.HasKey(e => e.Id);

			entity.Property(e => e.Name)
				.IsRequired()
				.HasMaxLength(100);

			entity.Property(e => e.Description)
				.HasMaxLength(500);

			entity.Property(e => e.Price)
				.HasColumnType("money");

			entity.Property(e => e.MinPrice)
				.HasColumnType("money");

			entity.Property(e => e.CreatedOn)
				.IsRequired();

			entity.Property(e => e.UpdatedOn)
				.IsRequired();
		});

		// StoreProduct junction table configuration (many-to-many)
		modelBuilder.Entity<StoreProductDbModel>(entity =>
		{
			entity.ToTable("StoreProducts");

			// Composite primary key
			entity.HasKey(sp => new { sp.StoreId, sp.ProductId });

			entity.Property(e => e.CreatedFromCentral)
				.IsRequired();

			entity.Property(e => e.CreatedOn)
				.IsRequired();

			// Relationship to Store
			entity.HasOne(sp => sp.Store)
				.WithMany(s => s.StoreProducts)
				.HasForeignKey(sp => sp.StoreId)
				.OnDelete(DeleteBehavior.Cascade);

			// Relationship to Product
			entity.HasOne(sp => sp.Product)
				.WithMany(p => p.StoreProducts)
				.HasForeignKey(sp => sp.ProductId)
				.OnDelete(DeleteBehavior.Cascade);

			// Index for faster queries
			entity.HasIndex(sp => sp.StoreId);
			entity.HasIndex(sp => sp.ProductId);
		});

		base.OnModelCreating(modelBuilder);
	}
}
