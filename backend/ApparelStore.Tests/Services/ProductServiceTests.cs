using ApparelStore.Core.DTOs;
using ApparelStore.Core.Entities;
using ApparelStore.Core.Interfaces;
using ApparelStore.Infrastructure.Services;
using FluentAssertions;
using Moq;
using Xunit;

namespace ApparelStore.Tests.Services;

public class ProductServiceTests
{
    private readonly Mock<IUnitOfWork> _unitOfWorkMock;
    private readonly ProductService _productService;

    public ProductServiceTests()
    {
        _unitOfWorkMock = new Mock<IUnitOfWork>();
        _productService = new ProductService(_unitOfWorkMock.Object);
    }

    [Fact]
    public async Task GetAllProductsAsync_ReturnsAllProducts()
    {
        // Arrange
        var products = new List<Product>
        {
            new Product { Id = 1, Name = "Test Product 1", Price = 29.99m, Category = new Category { Id = 1, Name = "Test", Slug = "test" } },
            new Product { Id = 2, Name = "Test Product 2", Price = 39.99m, Category = new Category { Id = 1, Name = "Test", Slug = "test" } }
        };

        _unitOfWorkMock.Setup(u => u.Products.GetProductsWithDetailsAsync())
            .ReturnsAsync(products);

        // Act
        var result = await _productService.GetAllProductsAsync();

        // Assert
        result.Should().HaveCount(2);
        result.Should().Contain(p => p.Name == "Test Product 1");
    }

    [Fact]
    public async Task GetProductByIdAsync_WithValidId_ReturnsProduct()
    {
        // Arrange
        var product = new Product 
        { 
            Id = 1, 
            Name = "Test Product", 
            Price = 29.99m,
            Category = new Category { Id = 1, Name = "Test", Slug = "test" }
        };

        _unitOfWorkMock.Setup(u => u.Products.GetProductWithDetailsAsync(1))
            .ReturnsAsync(product);

        // Act
        var result = await _productService.GetProductByIdAsync(1);

        // Assert
        result.Should().NotBeNull();
        result!.Name.Should().Be("Test Product");
        result.Price.Should().Be(29.99m);
    }

    [Fact]
    public async Task GetProductByIdAsync_WithInvalidId_ReturnsNull()
    {
        // Arrange
        _unitOfWorkMock.Setup(u => u.Products.GetProductWithDetailsAsync(It.IsAny<int>()))
            .ReturnsAsync((Product?)null);

        // Act
        var result = await _productService.GetProductByIdAsync(999);

        // Assert
        result.Should().BeNull();
    }

    [Fact]
    public async Task CreateProductAsync_CreatesProduct()
    {
        // Arrange
        var createDto = new CreateProductDto
        {
            Name = "New Product",
            Description = "Description",
            Brand = "TestBrand",
            Price = 49.99m,
            SKU = "TEST123",
            Material = "Cotton",
            CareInstructions = "Machine wash",
            Gender = "Unisex",
            CategoryId = 1
        };

        _unitOfWorkMock.Setup(u => u.Products.AddAsync(It.IsAny<Product>()))
            .ReturnsAsync((Product p) => p);
        _unitOfWorkMock.Setup(u => u.SaveChangesAsync())
            .ReturnsAsync(1);

        // Act
        var result = await _productService.CreateProductAsync(createDto);

        // Assert
        result.Should().NotBeNull();
        result.Name.Should().Be("New Product");
        _unitOfWorkMock.Verify(u => u.Products.AddAsync(It.IsAny<Product>()), Times.Once);
        _unitOfWorkMock.Verify(u => u.SaveChangesAsync(), Times.Once);
    }

    [Fact]
    public async Task SearchProductsAsync_ReturnsMatchingProducts()
    {
        // Arrange
        var products = new List<Product>
        {
            new Product { Id = 1, Name = "Blue Shirt", Price = 29.99m, Category = new Category { Id = 1, Name = "Test", Slug = "test" } },
            new Product { Id = 2, Name = "Blue Jeans", Price = 49.99m, Category = new Category { Id = 1, Name = "Test", Slug = "test" } }
        };

        _unitOfWorkMock.Setup(u => u.Products.SearchProductsAsync("Blue"))
            .ReturnsAsync(products);

        // Act
        var result = await _productService.SearchProductsAsync("Blue");

        // Assert
        result.Should().HaveCount(2);
        result.Should().OnlyContain(p => p.Name.Contains("Blue"));
    }

    [Fact]
    public async Task DeleteProductAsync_WithValidId_SetsInactive()
    {
        // Arrange
        var product = new Product { Id = 1, Name = "Test", IsActive = true };

        _unitOfWorkMock.Setup(u => u.Products.GetByIdAsync(1))
            .ReturnsAsync(product);
        _unitOfWorkMock.Setup(u => u.SaveChangesAsync())
            .ReturnsAsync(1);

        // Act
        var result = await _productService.DeleteProductAsync(1);

        // Assert
        result.Should().BeTrue();
        product.IsActive.Should().BeFalse();
    }
}
