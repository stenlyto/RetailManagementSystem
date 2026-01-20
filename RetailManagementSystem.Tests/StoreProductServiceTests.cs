using FluentAssertions;
using Microsoft.Extensions.Logging;
using Moq;
using RetailManagementSystem.Domain.Entities;
using RetailManagementSystem.Domain.Repositories;
using RetailManagementSystem.Domain.Services;
using RetailManagementSystem.Infrastructure.Services;
using Xunit;

namespace RetailManagementSystem.Tests;

/// <summary>
/// Happy path unit tests for Store Product operations
/// </summary>
public class StoreProductServiceTests
{
	private readonly Mock<IProductRepository> _mockProductRepository;
	private readonly Mock<ICentralSyncService> _mockSyncService;
	private readonly Mock<ILogger<ProductService>> _mockLogger;
	private readonly ProductService _productService;

	public StoreProductServiceTests()
	{
		_mockProductRepository = new Mock<IProductRepository>();
		_mockSyncService = new Mock<ICentralSyncService>();
		_mockLogger = new Mock<ILogger<ProductService>>();

		_productService = new ProductService(
			_mockProductRepository.Object,
			_mockSyncService.Object,
			_mockLogger.Object);
	}

	[Fact]
	public async Task CreateProduct_ShouldCreateProductAndSyncToCentral()
	{
		// Arrange
		var product = Product.Create("KitKat", "Chocolate wafer bar", 2.50m, 2.00m);

		_mockProductRepository
			.Setup(r => r.AddAsync(It.IsAny<Product>(), It.IsAny<CancellationToken>()))
			.ReturnsAsync((Product p, CancellationToken _) => p);

		_mockSyncService
			.Setup(s => s.SyncProductToCentralAsync(It.IsAny<Product>(), It.IsAny<CancellationToken>()))
			.ReturnsAsync(true);

		// Act
		var result = await _productService.CreateProductAsync(product);

		// Assert
		result.Should().NotBeNull();
		result.Id.Should().NotBeEmpty();
		result.Name.Should().Be("KitKat");
		result.Description.Should().Be("Chocolate wafer bar");
		result.Price.Should().Be(2.50m);
		result.MinPrice.Should().Be(2.00m);

		_mockProductRepository.Verify(r => r.AddAsync(It.IsAny<Product>(), It.IsAny<CancellationToken>()), Times.Once);
		_mockSyncService.Verify(s => s.SyncProductToCentralAsync(It.IsAny<Product>(), It.IsAny<CancellationToken>()), Times.Once);
	}

	[Fact]
	public async Task UpdateProduct_ShouldUpdateProductAndSyncToCentral()
	{
		// Arrange
		var existingProduct = new Product
		{
			Id = Guid.NewGuid(),
			Name = "Snickers",
			Description = "Chocolate bar with nuts",
			Price = 3.00m,
			MinPrice = 2.50m,
			CreatedOn = DateTime.UtcNow.AddDays(-1),
			UpdatedOn = DateTime.UtcNow.AddDays(-1)
		};

		var updatedProduct = new Product
		{
			Id = existingProduct.Id,
			Name = "Snickers King Size",
			Description = "Large chocolate bar with nuts",
			Price = 4.50m,
			MinPrice = 3.50m,
			CreatedOn = existingProduct.CreatedOn,
			UpdatedOn = DateTime.UtcNow
		};

		_mockProductRepository
			.Setup(r => r.GetByIdAsync(existingProduct.Id, It.IsAny<CancellationToken>()))
			.ReturnsAsync(existingProduct);

		_mockProductRepository
			.Setup(r => r.UpdateAsync(It.IsAny<Product>(), It.IsAny<CancellationToken>()))
			.ReturnsAsync((Product p, CancellationToken _) => p);

		_mockSyncService
			.Setup(s => s.SyncProductToCentralAsync(It.IsAny<Product>(), It.IsAny<CancellationToken>()))
			.ReturnsAsync(true);

		// Act
		var result = await _productService.UpdateProductAsync(updatedProduct);

		// Assert
		result.Should().NotBeNull();
		result!.Name.Should().Be("Snickers King Size");
		result.Description.Should().Be("Large chocolate bar with nuts");
		result.Price.Should().Be(4.50m);
		result.MinPrice.Should().Be(3.50m);

		_mockProductRepository.Verify(r => r.UpdateAsync(It.IsAny<Product>(), It.IsAny<CancellationToken>()), Times.Once);
		_mockSyncService.Verify(s => s.SyncProductToCentralAsync(It.IsAny<Product>(), It.IsAny<CancellationToken>()), Times.Once);
	}

	[Fact]
	public async Task GetAllProducts_ShouldReturnAllProducts()
	{
		// Arrange
		var products = new List<Product>
		{
			new Product { Id = Guid.NewGuid(), Name = "Product A", Description = "Description A", Price = 1.00m, MinPrice = 0.80m },
			new Product { Id = Guid.NewGuid(), Name = "Product B", Description = "Description B", Price = 2.00m, MinPrice = 1.60m },
			new Product { Id = Guid.NewGuid(), Name = "Product C", Description = "Description C", Price = 3.00m, MinPrice = 2.40m }
		};

		_mockProductRepository
			.Setup(r => r.GetAllAsync(It.IsAny<CancellationToken>()))
			.ReturnsAsync(products);

		// Act
		var result = await _productService.GetAllProductsAsync();

		// Assert
		result.Should().HaveCount(3);
		result.Select(p => p.Name).Should().BeEquivalentTo(["Product A", "Product B", "Product C"]);
	}

	[Fact]
	public async Task DeleteProduct_ShouldDeleteProductAndSyncToCentral()
	{
		// Arrange
		var productId = Guid.NewGuid();

		_mockProductRepository
			.Setup(r => r.DeleteAsync(productId, It.IsAny<CancellationToken>()))
			.ReturnsAsync(true);

		_mockSyncService
			.Setup(s => s.DeleteProductFromCentralAsync(productId, It.IsAny<CancellationToken>()))
			.ReturnsAsync(true);

		// Act
		var result = await _productService.DeleteProductAsync(productId);

		// Assert
		result.Should().BeTrue();

		_mockProductRepository.Verify(r => r.DeleteAsync(productId, It.IsAny<CancellationToken>()), Times.Once);
		_mockSyncService.Verify(s => s.DeleteProductFromCentralAsync(productId, It.IsAny<CancellationToken>()), Times.Once);
	}

	[Fact]
	public async Task UpsertFromCentral_ShouldCreateNewProduct_WhenProductDoesNotExist()
	{
		// Arrange
		var product = new Product
		{
			Id = Guid.NewGuid(),
			Name = "Central Product",
			Description = "Product pushed from Central",
			Price = 5.00m,
			MinPrice = 4.00m,
			CreatedOn = DateTime.UtcNow.AddDays(-1),
			UpdatedOn = DateTime.UtcNow
		};

		_mockProductRepository
			.Setup(r => r.GetByIdAsync(product.Id, It.IsAny<CancellationToken>()))
			.ReturnsAsync((Product?)null);

		_mockProductRepository
			.Setup(r => r.AddAsync(It.IsAny<Product>(), It.IsAny<CancellationToken>()))
			.ReturnsAsync((Product p, CancellationToken _) => p);

		// Act
		var result = await _productService.UpsertFromCentralAsync(product);

		// Assert
		result.Should().NotBeNull();
		result.Id.Should().Be(product.Id);
		result.Name.Should().Be("Central Product");

		_mockProductRepository.Verify(r => r.AddAsync(It.IsAny<Product>(), It.IsAny<CancellationToken>()), Times.Once);
	}

	[Fact]
	public async Task UpsertFromCentral_ShouldUpdateExistingProduct_WhenProductExists()
	{
		// Arrange
		var existingProduct = new Product
		{
			Id = Guid.NewGuid(),
			Name = "Original Name",
			Description = "Original Description",
			Price = 1.00m,
			MinPrice = 0.80m,
			CreatedOn = DateTime.UtcNow.AddDays(-2),
			UpdatedOn = DateTime.UtcNow.AddDays(-1)
		};

		var updatedProduct = new Product
		{
			Id = existingProduct.Id,
			Name = "Updated from Central",
			Description = "Updated Description",
			Price = 2.00m,
			MinPrice = 1.50m,
			CreatedOn = existingProduct.CreatedOn,
			UpdatedOn = DateTime.UtcNow
		};

		_mockProductRepository
			.Setup(r => r.GetByIdAsync(existingProduct.Id, It.IsAny<CancellationToken>()))
			.ReturnsAsync(existingProduct);

		_mockProductRepository
			.Setup(r => r.UpdateAsync(It.IsAny<Product>(), It.IsAny<CancellationToken>()))
			.ReturnsAsync((Product p, CancellationToken _) => p);

		// Act
		var result = await _productService.UpsertFromCentralAsync(updatedProduct);

		// Assert
		result.Should().NotBeNull();
		result.Id.Should().Be(existingProduct.Id);
		result.Name.Should().Be("Updated from Central");
		result.Description.Should().Be("Updated Description");
		result.Price.Should().Be(2.00m);

		_mockProductRepository.Verify(r => r.UpdateAsync(It.IsAny<Product>(), It.IsAny<CancellationToken>()), Times.Once);
	}

	[Fact]
	public async Task GetProductById_ShouldReturnProduct_WhenExists()
	{
		// Arrange
		var product = new Product
		{
			Id = Guid.NewGuid(),
			Name = "Test Product",
			Description = "Test Description",
			Price = 5.00m,
			MinPrice = 4.00m,
			CreatedOn = DateTime.UtcNow,
			UpdatedOn = DateTime.UtcNow
		};

		_mockProductRepository
			.Setup(r => r.GetByIdAsync(product.Id, It.IsAny<CancellationToken>()))
			.ReturnsAsync(product);

		// Act
		var result = await _productService.GetProductByIdAsync(product.Id);

		// Assert
		result.Should().NotBeNull();
		result!.Id.Should().Be(product.Id);
		result.Name.Should().Be("Test Product");
	}

	[Fact]
	public async Task GetProductById_ShouldReturnNull_WhenNotExists()
	{
		// Arrange
		var productId = Guid.NewGuid();

		_mockProductRepository
			.Setup(r => r.GetByIdAsync(productId, It.IsAny<CancellationToken>()))
			.ReturnsAsync((Product?)null);

		// Act
		var result = await _productService.GetProductByIdAsync(productId);

		// Assert
		result.Should().BeNull();
	}
}
