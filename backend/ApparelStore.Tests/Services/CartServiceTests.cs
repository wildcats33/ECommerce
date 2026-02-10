using ApparelStore.Core.DTOs;
using ApparelStore.Core.Entities;
using ApparelStore.Core.Interfaces;
using ApparelStore.Infrastructure.Services;
using FluentAssertions;
using Moq;
using Xunit;

namespace ApparelStore.Tests.Services;

public class CartServiceTests
{
    private readonly Mock<IUnitOfWork> _unitOfWorkMock;
    private readonly CartService _cartService;

    public CartServiceTests()
    {
        _unitOfWorkMock = new Mock<IUnitOfWork>();
        _cartService = new CartService(_unitOfWorkMock.Object);
    }

    [Fact]
    public async Task GetCartByUserIdAsync_WithExistingCart_ReturnsCart()
    {
        // Arrange
        var userId = "user123";
        var cart = new Cart
        {
            Id = 1,
            UserId = userId,
            Items = new List<CartItem>
            {
                new CartItem
                {
                    Id = 1,
                    Quantity = 2,
                    ProductVariant = new ProductVariant
                    {
                        Size = "M",
                        Color = "Blue",
                        Product = new Product
                        {
                            Name = "Test Product",
                            Price = 29.99m,
                            Images = new List<ProductImage>()
                        }
                    }
                }
            }
        };

        _unitOfWorkMock.Setup(u => u.Carts.GetCartByUserIdAsync(userId))
            .ReturnsAsync(cart);

        // Act
        var result = await _cartService.GetCartByUserIdAsync(userId);

        // Assert
        result.Should().NotBeNull();
        result!.Items.Should().HaveCount(1);
    }

    [Fact]
    public async Task AddToCartAsync_WithNewCart_CreatesCart()
    {
        // Arrange
        var userId = "user123";
        var addToCartDto = new AddToCartDto
        {
            ProductVariantId = 1,
            Quantity = 2
        };

        Cart? nullCart = null;
        _unitOfWorkMock.SetupSequence(u => u.Carts.GetCartByUserIdAsync(userId))
            .ReturnsAsync(nullCart)
            .ReturnsAsync(new Cart
            {
                Id = 1,
                UserId = userId,
                Items = new List<CartItem>
                {
                    new CartItem
                    {
                        ProductVariantId = 1,
                        Quantity = 2,
                        ProductVariant = new ProductVariant
                        {
                            Size = "M",
                            Color = "Blue",
                            Product = new Product
                            {
                                Name = "Test",
                                Price = 29.99m,
                                Images = new List<ProductImage>()
                            }
                        }
                    }
                }
            });

        _unitOfWorkMock.Setup(u => u.Carts.AddAsync(It.IsAny<Cart>()))
            .ReturnsAsync((Cart c) => { c.Id = 1; return c; });
        _unitOfWorkMock.Setup(u => u.SaveChangesAsync())
            .ReturnsAsync(1);

        // Act
        var result = await _cartService.AddToCartAsync(userId, addToCartDto);

        // Assert
        result.Should().NotBeNull();
        _unitOfWorkMock.Verify(u => u.Carts.AddAsync(It.IsAny<Cart>()), Times.Once);
    }

    [Fact]
    public async Task RemoveCartItemAsync_WithValidItem_RemovesItem()
    {
        // Arrange
        var userId = "user123";
        var cartItemId = 1;
        var cart = new Cart
        {
            Id = 1,
            UserId = userId,
            Items = new List<CartItem>
            {
                new CartItem
                {
                    Id = cartItemId,
                    ProductVariant = new ProductVariant
                    {
                        Product = new Product { Images = new List<ProductImage>() }
                    }
                }
            }
        };

        _unitOfWorkMock.Setup(u => u.Carts.GetCartByUserIdAsync(userId))
            .ReturnsAsync(cart);
        _unitOfWorkMock.Setup(u => u.SaveChangesAsync())
            .ReturnsAsync(1);

        // Act
        var result = await _cartService.RemoveCartItemAsync(userId, cartItemId);

        // Assert
        result.Should().BeTrue();
        cart.Items.Should().BeEmpty();
    }
}
