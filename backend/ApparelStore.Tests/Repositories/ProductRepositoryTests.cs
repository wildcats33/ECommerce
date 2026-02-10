using ApparelStore.Core.Entities;
using ApparelStore.Infrastructure.Data;
using ApparelStore.Infrastructure.Repositories;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Xunit;

namespace ApparelStore.Tests.Repositories;

public class ProductRepositoryTests
{
    private ApparelStoreDbContext GetInMemoryContext()
    {
        var options = new DbContextOptionsBuilder<ApparelStoreDbContext>()
            .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
            .Options;

        return new ApparelStoreDbContext(options);
    }

    [Fact]
    public async Task GetProductsWithDetailsAsync_ReturnsActiveProducts()
    {
        // Arrange
        using var context = GetInMemoryContext();
        var repository = new ProductRepository(context);

        var category = new Category { Id = 1, Name = "Test", Slug = "test" };
        context.Categories.Add(category);

        var product1 = new Product { Id = 1, Name = "Product 1", Price = 29.99m, CategoryId = 1, IsActive = true };
        var product2 = new Product { Id = 2, Name = "Product 2", Price = 39.99m, CategoryId = 1, IsActive = false };
        
        context.Products.AddRange(product1, product2);
        await context.SaveChangesAsync();

        // Act
        var result = await repository.GetProductsWithDetailsAsync();

        // Assert
        result.Should().HaveCount(1);
        result.Should().Contain(p => p.Name == "Product 1");
    }

    [Fact]
    public async Task SearchProductsAsync_FindsMatchingProducts()
    {
        // Arrange
        using var context = GetInMemoryContext();
        var repository = new ProductRepository(context);

        var category = new Category { Id = 1, Name = "Test", Slug = "test" };
        context.Categories.Add(category);

        var product1 = new Product { Id = 1, Name = "Blue Shirt", Price = 29.99m, CategoryId = 1, IsActive = true };
        var product2 = new Product { Id = 2, Name = "Red Jeans", Price = 49.99m, CategoryId = 1, IsActive = true };
        
        context.Products.AddRange(product1, product2);
        await context.SaveChangesAsync();

        // Act
        var result = await repository.SearchProductsAsync("Blue");

        bool containsBlue = result.Any(p => p.Name.Contains("Blue", StringComparison.OrdinalIgnoreCase));
        Assert.True(containsBlue, "Expected at least one product to contain 'Blue' in the name.");

        // Assert
        result.Should().HaveCount(1);
        result.First().Name.Should().Be("Blue Shirt");       
    }

    [Fact]
    public async Task GetProductsByCategoryAsync_ReturnsProductsInCategory()
    {
        // Arrange
        using var context = GetInMemoryContext();
        var repository = new ProductRepository(context);

        var category1 = new Category { Id = 1, Name = "Category 1", Slug = "cat1" };
        var category2 = new Category { Id = 2, Name = "Category 2", Slug = "cat2" };
        context.Categories.AddRange(category1, category2);

        var product1 = new Product { Id = 1, Name = "Product 1", Price = 29.99m, CategoryId = 1, IsActive = true };
        var product2 = new Product { Id = 2, Name = "Product 2", Price = 39.99m, CategoryId = 2, IsActive = true };
        
        context.Products.AddRange(product1, product2);
        await context.SaveChangesAsync();

        // Act
        var result = await repository.GetProductsByCategoryAsync(1);

        // Assert
        result.Should().HaveCount(1);
        result.First().CategoryId.Should().Be(1);
    }
}
