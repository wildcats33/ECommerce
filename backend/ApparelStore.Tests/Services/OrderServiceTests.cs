using ApparelStore.Core.DTOs;
using ApparelStore.Core.Entities;
using ApparelStore.Core.Interfaces;
using ApparelStore.Infrastructure.Services;
using FluentAssertions;
using Moq;
using Xunit;

namespace ApparelStore.Tests.Services;

public class OrderServiceTests
{
    private readonly Mock<IUnitOfWork> _unitOfWorkMock;
    private readonly OrderService _orderService;

    public OrderServiceTests()
    {
        _unitOfWorkMock = new Mock<IUnitOfWork>();
        _orderService = new OrderService(_unitOfWorkMock.Object);
    }

    [Fact]
    public async Task CreateOrderAsync_WithValidCart_CreatesOrder()
    {
        // Arrange
        var userId = "user123";
        var createOrderDto = new CreateOrderDto
        {
            ShippingAddressId = 1,
            PaymentMethod = "Credit Card"
        };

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
                        Id = 1,
                        StockQuantity = 10,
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

        var order = new Order
        {
            Id = 1,
            OrderNumber = "ORD-123",
            UserId = userId,
            Items = new List<OrderItem>(),
            ShippingAddress = new Address { FirstName = "John", LastName = "Doe", City = "Test" }
        };

        _unitOfWorkMock.Setup(u => u.Carts.GetCartByUserIdAsync(userId))
            .ReturnsAsync(cart);
        _unitOfWorkMock.Setup(u => u.Orders.AddAsync(It.IsAny<Order>()))
            .ReturnsAsync(order);
        _unitOfWorkMock.Setup(u => u.Orders.GetOrderWithDetailsAsync(It.IsAny<int>()))
            .ReturnsAsync(order);
        _unitOfWorkMock.Setup(u => u.SaveChangesAsync())
            .ReturnsAsync(1);

        // Act
        var result = await _orderService.CreateOrderAsync(userId, createOrderDto);

        // Assert
        result.Should().NotBeNull();
        result.UserId.Should().Be(userId);
        _unitOfWorkMock.Verify(u => u.Orders.AddAsync(It.IsAny<Order>()), Times.Once);
        cart.Items.Should().BeEmpty(); // Cart should be cleared
    }

    [Fact]
    public async Task CreateOrderAsync_WithEmptyCart_ThrowsException()
    {
        // Arrange
        var userId = "user123";
        var createOrderDto = new CreateOrderDto();
        Cart? nullCart = null;

        _unitOfWorkMock.Setup(u => u.Carts.GetCartByUserIdAsync(userId))
            .ReturnsAsync(nullCart);

        // Act & Assert
        await Assert.ThrowsAsync<InvalidOperationException>(
            () => _orderService.CreateOrderAsync(userId, createOrderDto));
    }

    [Fact]
    public async Task GetUserOrdersAsync_ReturnsUserOrders()
    {
        // Arrange
        var userId = "user123";
        var orders = new List<Order>
        {
            new Order
            {
                Id = 1,
                OrderNumber = "ORD-1",
                UserId = userId,
                Items = new List<OrderItem>(),
                ShippingAddress = new Address { City = "Test" }
            },
            new Order
            {
                Id = 2,
                OrderNumber = "ORD-2",
                UserId = userId,
                Items = new List<OrderItem>(),
                ShippingAddress = new Address { City = "Test" }
            }
        };

        _unitOfWorkMock.Setup(u => u.Orders.GetOrdersByUserIdAsync(userId))
            .ReturnsAsync(orders);

        // Act
        var result = await _orderService.GetUserOrdersAsync(userId);

        // Assert
        result.Should().HaveCount(2);
        result.Should().OnlyContain(o => o.UserId == userId);
    }

    [Fact]
    public async Task CancelOrderAsync_WithValidOrder_CancelsOrder()
    {
        // Arrange
        var userId = "user123";
        var orderId = 1;
        var order = new Order
        {
            Id = orderId,
            UserId = userId,
            Status = "Pending"
        };

        _unitOfWorkMock.Setup(u => u.Orders.GetByIdAsync(orderId))
            .ReturnsAsync(order);
        _unitOfWorkMock.Setup(u => u.SaveChangesAsync())
            .ReturnsAsync(1);

        // Act
        var result = await _orderService.CancelOrderAsync(orderId, userId);

        // Assert
        result.Should().BeTrue();
        order.Status.Should().Be("Cancelled");
        order.CancelledDate.Should().NotBeNull();
    }

    [Fact]
    public async Task CancelOrderAsync_WithShippedOrder_ReturnsFalse()
    {
        // Arrange
        var userId = "user123";
        var orderId = 1;
        var order = new Order
        {
            Id = orderId,
            UserId = userId,
            Status = "Shipped"
        };

        _unitOfWorkMock.Setup(u => u.Orders.GetByIdAsync(orderId))
            .ReturnsAsync(order);

        // Act
        var result = await _orderService.CancelOrderAsync(orderId, userId);

        // Assert
        result.Should().BeFalse();
        order.Status.Should().Be("Shipped"); // Status unchanged
    }
}
