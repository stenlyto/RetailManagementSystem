using FluentAssertions;
using Microsoft.Extensions.Logging;
using Moq;
using RetailManagementSystem.Domain.Entities;
using RetailManagementSystem.Domain.Repositories;
using RetailManagementSystem.Domain.Services;
using RetailManagementSystem.Infrastructure.Services;
using Xunit;
using StoreEntity = RetailManagementSystem.Domain.Entities.Store;

namespace RetailManagementSystem.Tests;

/// <summary>
/// Happy path unit tests for Central Product operations
/// </summary>
public class CentralProductServiceTests
{
	private readonly Mock<ICentralProductRepository> _mockProductRepository;
	private readonly Mock<IStoreRepository> _mockStoreRepository;
	private readonly Mock<IStoreSyncService> _mockSyncService;
	private readonly Mock<ILogger<CentralProductService>> _mockLogger;
	private readonly CentralProductService _productService;
	private readonly StoreEntity _testStore;

	public CentralProductServiceTests()
	{
		_mockProductRepository = new Mock<ICentralProductRepository>();
		_mockStoreRepository = new Mock<IStoreRepository>();
		_mockSyncService = new Mock<IStoreSyncService>();
		_mockLogger = new Mock<ILogger<CentralProductService>>();

		_productService = new CentralProductService(
			_mockProductRepository.Object,
			_mockStoreRepository.Object,
			_mockSyncService.Object,
			_mockLogger.Object);

		_testStore = StoreEntity.Create("BILLA-LYULIN", "Billa Lyulin", "https://localhost:5000");
	}

	[Fact]
	public async Task CreateProductForStores_ShouldCreateProductAndPushToStores()
	{
		// Arrange
		var product = CentralProduct.Create("Snickers", "Chocolate bar for Lyulin only", 3.00m, 2.50m);
		var storeIds = new[] { _testStore.Id };

		_mockStoreRepository
			.Setup(r => r.GetByIdAsync(_testStore.Id, It.IsAny<CancellationToken>()))
			.ReturnsAsync(_testStore);

		_mockProductRepository
			.Setup(r => r.AddAsync(It.IsAny<CentralProduct>(), It.IsAny<CancellationToken>()))
			.ReturnsAsync((CentralProduct p, CancellationToken _) => p);

		_mockProductRepository
			.Setup(r => r.GetByIdWithStoresAsync(It.IsAny<Guid>(), It.IsAny<CancellationToken>()))
			.ReturnsAsync((Guid id, CancellationToken _) =>
			{
				var p = CentralProduct.Create("Snickers", "Chocolate bar for Lyulin only", 3.00m, 2.50m);
				p.StoreProducts.Add(new StoreProduct
				{
					StoreId = _testStore.Id,
					ProductId = id,
					Store = _testStore,
					CreatedFromCentral = true,
					CreatedOn = DateTime.UtcNow
				});
				return p;
			});

		_mockSyncService
			.Setup(s => s.PushProductToStoreAsync(It.IsAny<CentralProduct>(), It.IsAny<StoreEntity>(), It.IsAny<CancellationToken>()))
			.ReturnsAsync(true);

		// Act
		var result = await _productService.CreateProductForStoresAsync(product, storeIds);

		// Assert
		result.Should().NotBeNull();
		result.Id.Should().NotBeEmpty();
		result.Name.Should().Be("Snickers");
		result.StoreProducts.Should().HaveCount(1);
		result.StoreProducts.First().StoreId.Should().Be(_testStore.Id);

		_mockProductRepository.Verify(r => r.AddAsync(It.IsAny<CentralProduct>(), It.IsAny<CancellationToken>()), Times.Once);
		_mockSyncService.Verify(s => s.PushProductToStoreAsync(It.IsAny<CentralProduct>(), It.IsAny<StoreEntity>(), It.IsAny<CancellationToken>()), Times.Once);
	}

	[Fact]
	public async Task ReceiveProductFromStore_ShouldCreateNewProductInCentral()
	{
		// Arrange
		var incomingProduct = CentralProduct.Create("KitKat", "Product added in Lyulin store", 2.50m, 2.00m);

		CentralProduct? addedProduct = null;

		_mockStoreRepository
			.Setup(r => r.GetByCodeAsync("BILLA-LYULIN", It.IsAny<CancellationToken>()))
			.ReturnsAsync(_testStore);

		_mockProductRepository
			.Setup(r => r.GetByIdAsync(incomingProduct.Id, It.IsAny<CancellationToken>()))
			.ReturnsAsync(() => addedProduct);

		_mockProductRepository
			.Setup(r => r.AddAsync(It.IsAny<CentralProduct>(), It.IsAny<CancellationToken>()))
			.ReturnsAsync((CentralProduct p, CancellationToken _) =>
			{
				foreach (var sp in p.StoreProducts)
				{
					sp.Store = _testStore;
				}
				addedProduct = p;
				return p;
			});

		// Act
		var result = await _productService.ReceiveProductFromStoreAsync(incomingProduct, "BILLA-LYULIN");

		// Assert
		result.Should().NotBeNull();
		result.Id.Should().Be(incomingProduct.Id);
		result.Name.Should().Be("KitKat");
		result.StoreProducts.Should().HaveCount(1);
		result.StoreProducts.First().CreatedFromCentral.Should().BeFalse();

		_mockProductRepository.Verify(r => r.AddAsync(It.IsAny<CentralProduct>(), It.IsAny<CancellationToken>()), Times.Once);
	}

	[Fact]
	public async Task GetProductsByStore_ShouldReturnOnlyProductsForThatStore()
	{
		// Arrange
		var product1 = CentralProduct.Create("Lyulin Product 1", null, 1.00m, 0.80m);
		product1.StoreProducts.Add(new StoreProduct
		{
			StoreId = _testStore.Id,
			ProductId = product1.Id,
			Store = _testStore,
			CreatedFromCentral = true,
			CreatedOn = DateTime.UtcNow
		});

		var product2 = CentralProduct.Create("Lyulin Product 2", null, 2.00m, 1.60m);
		product2.StoreProducts.Add(new StoreProduct
		{
			StoreId = _testStore.Id,
			ProductId = product2.Id,
			Store = _testStore,
			CreatedFromCentral = true,
			CreatedOn = DateTime.UtcNow
		});

		_mockProductRepository
			.Setup(r => r.GetByStoreIdAsync(_testStore.Id, It.IsAny<CancellationToken>()))
			.ReturnsAsync(new[] { product1, product2 });

		// Act
		var result = await _productService.GetProductsByStoreAsync(_testStore.Id);

		// Assert
		result.Should().HaveCount(2);
		result.Select(p => p.Name).Should().BeEquivalentTo(["Lyulin Product 1", "Lyulin Product 2"]);
	}

	[Fact]
	public async Task UpdateProduct_ShouldUpdateAndPushToAssociatedStores()
	{
		// Arrange
		var existingProduct = CentralProduct.Create("Original Name", "Original Description", 1.00m, 0.80m);
		existingProduct.StoreProducts.Add(new StoreProduct
		{
			StoreId = _testStore.Id,
			ProductId = existingProduct.Id,
			Store = _testStore,
			CreatedFromCentral = true,
			CreatedOn = DateTime.UtcNow
		});

		var updatedProduct = CentralProduct.Create("Updated Name", "Updated Description", 2.00m, 1.50m);
		// Copy the ID to simulate update
		var productIdField = typeof(CentralProduct).GetProperty("Id");
		productIdField!.SetValue(updatedProduct, existingProduct.Id);
		// Add the store association to the updated product (simulating what the repository would return)
		updatedProduct.StoreProducts.Add(new StoreProduct
		{
			StoreId = _testStore.Id,
			ProductId = updatedProduct.Id,
			Store = _testStore,
			CreatedFromCentral = true,
			CreatedOn = DateTime.UtcNow
		});

		_mockProductRepository
			.Setup(r => r.GetByIdAsync(existingProduct.Id, It.IsAny<CancellationToken>()))
			.ReturnsAsync(existingProduct);

		_mockProductRepository
			.Setup(r => r.UpdateAsync(It.IsAny<CentralProduct>(), It.IsAny<CancellationToken>()))
			.ReturnsAsync((CentralProduct p, CancellationToken _) => p);

		_mockSyncService
			.Setup(s => s.PushProductToStoreAsync(It.IsAny<CentralProduct>(), It.IsAny<StoreEntity>(), It.IsAny<CancellationToken>()))
			.ReturnsAsync(true);

		// Act
		var result = await _productService.UpdateProductAsync(updatedProduct);

		// Assert
		result.Should().NotBeNull();
		result!.Name.Should().Be("Updated Name");
		result.Description.Should().Be("Updated Description");
		result.Price.Should().Be(2.00m);

		_mockProductRepository.Verify(r => r.UpdateAsync(It.IsAny<CentralProduct>(), It.IsAny<CancellationToken>()), Times.Once);
		_mockSyncService.Verify(s => s.PushProductToStoreAsync(It.IsAny<CentralProduct>(), It.IsAny<StoreEntity>(), It.IsAny<CancellationToken>()), Times.Once);
	}

	[Fact]
	public async Task DeleteProduct_ShouldDeleteAndSyncToAssociatedStores()
	{
		// Arrange
		var product = CentralProduct.Create("To Delete", "Will be deleted", 1.00m, 0.80m);
		product.StoreProducts.Add(new StoreProduct
		{
			StoreId = _testStore.Id,
			ProductId = product.Id,
			Store = _testStore,
			CreatedFromCentral = true,
			CreatedOn = DateTime.UtcNow
		});

		_mockProductRepository
			.Setup(r => r.GetByIdAsync(product.Id, It.IsAny<CancellationToken>()))
			.ReturnsAsync(product);

		_mockProductRepository
			.Setup(r => r.DeleteAsync(product.Id, It.IsAny<CancellationToken>()))
			.ReturnsAsync(true);

		_mockSyncService
			.Setup(s => s.DeleteProductFromStoreAsync(product.Id, It.IsAny<StoreEntity>(), It.IsAny<CancellationToken>()))
			.ReturnsAsync(true);

		// Act
		var result = await _productService.DeleteProductAsync(product.Id);

		// Assert
		result.Should().BeTrue();

		_mockProductRepository.Verify(r => r.DeleteAsync(product.Id, It.IsAny<CancellationToken>()), Times.Once);
		_mockSyncService.Verify(s => s.DeleteProductFromStoreAsync(product.Id, It.IsAny<StoreEntity>(), It.IsAny<CancellationToken>()), Times.Once);
	}

	[Fact]
	public async Task AddProductToStore_ShouldAddAssociationAndSync()
	{
		// Arrange
		var product = CentralProduct.Create("Existing Product", "Description", 5.00m, 4.00m);
		var newStore = StoreEntity.Create("BILLA-DIANABAD", "Billa Dianabad", "https://localhost:5001");

		_mockProductRepository
			.Setup(r => r.GetByIdAsync(product.Id, It.IsAny<CancellationToken>()))
			.ReturnsAsync(product);

		_mockStoreRepository
			.Setup(r => r.GetByIdAsync(newStore.Id, It.IsAny<CancellationToken>()))
			.ReturnsAsync(newStore);

		_mockProductRepository
			.Setup(r => r.IsProductInStoreAsync(product.Id, newStore.Id, It.IsAny<CancellationToken>()))
			.ReturnsAsync(false);

		_mockProductRepository
			.Setup(r => r.AddProductToStoreAsync(product.Id, newStore.Id, true, It.IsAny<CancellationToken>()))
			.Returns(Task.CompletedTask);

		_mockSyncService
			.Setup(s => s.PushProductToStoreAsync(It.IsAny<CentralProduct>(), It.IsAny<StoreEntity>(), It.IsAny<CancellationToken>()))
			.ReturnsAsync(true);

		// Act
		var result = await _productService.AddProductToStoreAsync(product.Id, newStore.Id);

		// Assert
		result.Should().NotBeNull();

		_mockProductRepository.Verify(r => r.AddProductToStoreAsync(product.Id, newStore.Id, true, It.IsAny<CancellationToken>()), Times.Once);
		_mockSyncService.Verify(s => s.PushProductToStoreAsync(It.IsAny<CentralProduct>(), It.IsAny<StoreEntity>(), It.IsAny<CancellationToken>()), Times.Once);
	}

	[Fact]
	public async Task RemoveProductFromStore_ShouldRemoveAssociationAndSync()
	{
		// Arrange
		var product = CentralProduct.Create("Existing Product", "Description", 5.00m, 4.00m);

		_mockProductRepository
			.Setup(r => r.GetByIdAsync(product.Id, It.IsAny<CancellationToken>()))
			.ReturnsAsync(product);

		_mockStoreRepository
			.Setup(r => r.GetByIdAsync(_testStore.Id, It.IsAny<CancellationToken>()))
			.ReturnsAsync(_testStore);

		_mockProductRepository
			.Setup(r => r.IsProductInStoreAsync(product.Id, _testStore.Id, It.IsAny<CancellationToken>()))
			.ReturnsAsync(true);

		_mockProductRepository
			.Setup(r => r.RemoveProductFromStoreAsync(product.Id, _testStore.Id, It.IsAny<CancellationToken>()))
			.Returns(Task.CompletedTask);

		_mockSyncService
			.Setup(s => s.DeleteProductFromStoreAsync(product.Id, It.IsAny<StoreEntity>(), It.IsAny<CancellationToken>()))
			.ReturnsAsync(true);

		// Act
		var result = await _productService.RemoveProductFromStoreAsync(product.Id, _testStore.Id);

		// Assert
		result.Should().BeTrue();

		_mockProductRepository.Verify(r => r.RemoveProductFromStoreAsync(product.Id, _testStore.Id, It.IsAny<CancellationToken>()), Times.Once);
		_mockSyncService.Verify(s => s.DeleteProductFromStoreAsync(product.Id, It.IsAny<StoreEntity>(), It.IsAny<CancellationToken>()), Times.Once);
	}

	[Fact]
	public async Task GetAllProducts_ShouldReturnAllProducts()
	{
		// Arrange
		var product1 = CentralProduct.Create("Product 1", "Description 1", 1.00m, 0.80m);
		var product2 = CentralProduct.Create("Product 2", "Description 2", 2.00m, 1.60m);

		_mockProductRepository
			.Setup(r => r.GetAllAsync(It.IsAny<CancellationToken>()))
			.ReturnsAsync(new[] { product1, product2 });

		// Act
		var result = await _productService.GetAllProductsAsync();

		// Assert
		result.Should().HaveCount(2);
		result.Select(p => p.Name).Should().BeEquivalentTo(["Product 1", "Product 2"]);
	}

	[Fact]
	public async Task GetProductById_ShouldReturnProduct_WhenExists()
	{
		// Arrange
		var product = CentralProduct.Create("Test Product", "Test Description", 5.00m, 4.00m);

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
			.ReturnsAsync((CentralProduct?)null);

		// Act
		var result = await _productService.GetProductByIdAsync(productId);

		// Assert
		result.Should().BeNull();
	}
}
