using Microsoft.EntityFrameworkCore;
using RetailManagementSystem.Infrastructure.Database.Models;

namespace RetailManagementSystem.Infrastructure.Database;

public class StoreDbContext : DbContext
{
	public StoreDbContext(DbContextOptions<StoreDbContext> options) : base(options)
	{
	}

	public DbSet<ProductDbModel> Products => Set<ProductDbModel>();

	protected override void OnModelCreating(ModelBuilder modelBuilder)
	{
		modelBuilder.Entity<ProductDbModel>(entity =>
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

		base.OnModelCreating(modelBuilder);
	}
}
